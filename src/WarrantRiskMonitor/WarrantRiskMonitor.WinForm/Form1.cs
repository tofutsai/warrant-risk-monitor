using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WarrantRiskMonitor.WinForm.Models;

namespace WarrantRiskMonitor.WinForm
{
    public partial class Form1 : Form
    {
        private const string ApiBaseUrl = "https://localhost:7175/";

        private static readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri(ApiBaseUrl),
            Timeout = TimeSpan.FromSeconds(15)
        };

        private const int EM_SETCUEBANNER = 0x1501;
        
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern Int32 SendMessage(IntPtr hWnd, int msg, int wParam, [MarshalAs(UnmanagedType.LPWStr)] string lParam);

        // 防抖計時器（避免每打一個字就連續狂發 API 請求）
        private readonly Timer _searchDebounceTimer = new Timer { Interval = 300 };
        private readonly Timer _calcDebounceTimer = new Timer { Interval = 250 };

        private string _selectedWarrantId;
        private bool _isLoadingWarrants;

        public Form1()
        {
            InitializeComponent();
            InitializeCustomBehaviors();
            }

        private void InitializeCustomBehaviors()
        {
            // 設定搜尋框浮水印
            SendMessage(txtKeyword.Handle, EM_SETCUEBANNER, 0, "輸入權證代碼搜尋 (如 03001)...");

            // 綁定互動事件
            txtKeyword.TextChanged += (s, e) =>
            {
                _searchDebounceTimer.Stop();
                _searchDebounceTimer.Start();
            };

            _searchDebounceTimer.Tick += async (s, e) =>
            {
                _searchDebounceTimer.Stop();
                await LoadWarrantsAsync(txtKeyword.Text.Trim());
            };

            dgvWarrants.SelectionChanged += async (s, e) =>
            {
                if (_isLoadingWarrants) return;
                await OnWarrantSelectedAsync();
            };

            txtMarketPrice.TextChanged += (s, e) =>
            {
                _calcDebounceTimer.Stop();
                _calcDebounceTimer.Start();
            };

            _calcDebounceTimer.Tick += async (s, e) =>
            {
                _calcDebounceTimer.Stop();
                await CalculateHedgingAsync();
            };

            btnSave.Click += async (s, e) => await SaveTrialAsync();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            ResetCalculationDisplay();
            await LoadWarrantsAsync(string.Empty);
        }

        #region 1. 權證導覽列查詢 (GET /api/hedging/warrants)
        private async Task LoadWarrantsAsync(string keyword)
        {
            try
            {
                _isLoadingWarrants = true;
                string url = string.IsNullOrWhiteSpace(keyword)
                    ? "api/hedging/warrants"
                    : $"api/hedging/warrants?keyword={Uri.EscapeDataString(keyword)}";

                var response = await GetApiAsync<List<WarrantSummaryDto>>(url);
                if (response != null && response.Success)
                {
                    dgvWarrants.DataSource = response.Data;
                }
            }
            catch (Exception ex)
            {
                ShowToast($"載入權證清單失敗：{ex.Message}", isError: true);
            }
            finally
            {
                _isLoadingWarrants = false;
            }

            // 載入後自動選取第一筆並觸發明細與歷史查詢
            if (dgvWarrants.Rows.Count > 0)
            {
                dgvWarrants.Rows[0].Selected = true;
                await OnWarrantSelectedAsync();
            }
            else
            {
                _selectedWarrantId = null;
                lblWarrantInfo.Text = "查無符合條件的權證";
                ResetCalculationDisplay();
                dgvHistory.DataSource = null;
            }
        }
        #endregion

        #region 2. 選取權證 -> 載入明細與最近 10 筆歷史紀錄
        private async Task OnWarrantSelectedAsync()
        {
            if (dgvWarrants.SelectedRows.Count == 0) return;

            var item = dgvWarrants.SelectedRows[0].DataBoundItem as WarrantSummaryDto;
            if (item == null || item.WarrantId == _selectedWarrantId) return;

            _selectedWarrantId = item.WarrantId;

            // 平行呼叫「單一權證明細」與「歷史明細區」兩支 API
            var detailTask = LoadWarrantDetailAsync(_selectedWarrantId);
            var historyTask = LoadHistoryAsync(_selectedWarrantId);
            await Task.WhenAll(detailTask, historyTask);

            // 若輸入框已有股價，切換權證時自動重算一次
            await CalculateHedgingAsync();
        }

        private async Task LoadWarrantDetailAsync(string warrantId)
        {
            try
            {
                var response = await GetApiAsync<WarrantDetailDto>($"api/hedging/warrants/{Uri.EscapeDataString(warrantId)}");
                if (response != null && response.Success && response.Data != null)
                {
                    var d = response.Data;
                    lblWarrantInfo.Text = $"[{d.WarrantId}] {d.WarrantType} | 履約價：{d.StrikePrice:N2} | 行使比例：{d.ConversionRatio:0.####} | 庫存：{d.PositionQty:N0} 張";
                }
            }
            catch (Exception ex)
            {
                ShowToast($"取得權證明細失敗：{ex.Message}", isError: true);
            }
        }

        private async Task LoadHistoryAsync(string warrantId)
        {
            try
            {
                var response = await GetApiAsync<List<TrialLogDto>>($"api/hedging/warrants/{Uri.EscapeDataString(warrantId)}/trials");
                if (response != null && response.Success)
                {
                    dgvHistory.DataSource = response.Data;
                    if (dgvHistory.Columns["CreatedTime"] != null)
                    {
                        dgvHistory.Columns["CreatedTime"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss";
                    }
                }
            }
            catch (Exception ex)
            {
                ShowToast($"載入歷史明細失敗：{ex.Message}", isError: true);
            }
        }
        #endregion

        #region 3. 即時避險試算 (POST /api/hedging/calculate)
        private async Task CalculateHedgingAsync()
        {
            if (string.IsNullOrWhiteSpace(_selectedWarrantId))
            {
                ResetCalculationDisplay();
                return;
            }

            // 前端基礎數值檢核（空值或 <= 0 時清空顯示，不打無效請求）
            if (!decimal.TryParse(txtMarketPrice.Text.Trim(), out decimal marketPrice) || marketPrice <= 0)
            {
                ResetCalculationDisplay();
                return;
            }

            try
            {
                var payload = new CalculationRequestDto
                {
                    WarrantId = _selectedWarrantId,
                    MarketPrice = marketPrice
                };

                var response = await PostApiAsync<CalculationRequestDto, CalculationResultDto>("api/hedging/calculate", payload);
                if (response != null && response.Success && response.Data != null)
                {
                    lblTheoryPrice.Text = $"{response.Data.TheoryPrice:N4} 元";
                    lblHedgeQty.Text = $"{response.Data.HedgeQty:N2} 張 (Delta: {response.Data.Delta:0.0})";
                }
                else
                {
                    ResetCalculationDisplay();
                }
            }
            catch (Exception ex)
            {
                ResetCalculationDisplay();
                ShowToast($"試算發生異常：{ex.Message}", isError: true);
            }
        }

        private void ResetCalculationDisplay()
        {
            lblTheoryPrice.Text = "0.0000";
            lblHedgeQty.Text = "0.00";
        }
        #endregion

        #region 4. 儲存試算結果 (POST /api/hedging/trials) + Toast 提示
        private async Task SaveTrialAsync()
        {
            if (string.IsNullOrWhiteSpace(_selectedWarrantId))
            {
                ShowToast("請先從左側選擇一檔權證", isError: true);
                return;
            }

            decimal marketPrice;
            if (decimal.TryParse(txtMarketPrice.Text.Trim(), out marketPrice) is false || marketPrice <= 0)
            {
                ShowToast("請輸入大於 0 的有效標的股價", isError: true);
                txtMarketPrice.Focus();
                return;
            }

            try
            {
                btnSave.Enabled = false;

                var payload = new CalculationRequestDto
                {
                    WarrantId = _selectedWarrantId,
                    MarketPrice = marketPrice
                };

                var response = await PostApiAsync<CalculationRequestDto, TrialLogDto>("api/hedging/trials", payload);
                if (response != null && response.Success)
                {
                    // 跳出 Toast 成功提示，並立即刷新底部歷史明細區
                    ShowToast($"試算結果已成功儲存！（Log #{response.Data.LogId}）", isError: false);
                    await LoadHistoryAsync(_selectedWarrantId);
                }
                else
                {
                    string errMsg = response != null ? response.Message : "存檔失敗";
                    ShowToast(errMsg, isError: true);
                }
            }
            catch (Exception ex)
            {
                ShowToast($"存檔連線失敗：{ex.Message}", isError: true);
            }
            finally
            {
                btnSave.Enabled = true;
            }
        }
        #endregion

        #region HTTP 共用輔助與動態 Toast 通知元件
        private async Task<ApiResponse<T>> GetApiAsync<T>(string relativeUrl)
        {
            using (HttpResponseMessage httpResponse = await _httpClient.GetAsync(relativeUrl))
            {
                string json = await httpResponse.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ApiResponse<T>>(json);
            }
        }

        private async Task<ApiResponse<TResponse>> PostApiAsync<TRequest, TResponse>(string relativeUrl, TRequest payload)
        {
            string requestJson = JsonConvert.SerializeObject(payload);
            using (var content = new StringContent(requestJson, Encoding.UTF8, "application/json"))
            using (HttpResponseMessage httpResponse = await _httpClient.PostAsync(relativeUrl, content))
            {
                string responseJson = await httpResponse.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ApiResponse<TResponse>>(responseJson);
            }
        }

        private void ShowToast(string message, bool isError)
        {
            Panel toastPanel = new Panel
            {
                Size = new Size(320, 46),
                BackColor = isError ? Color.FromArgb(220, 53, 69) : Color.FromArgb(25, 135, 84),
                Padding = new Padding(12, 0, 12, 0)
            };

            Label toastLabel = new Label
            {
                Text = (isError ? "✕  " : "✓  ") + message,
                ForeColor = Color.White,
                Font = new Font("微軟正黑體", 10F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            toastPanel.Controls.Add(toastLabel);
            // 定位於視窗右上角
            toastPanel.Location = new Point(this.ClientSize.Width - toastPanel.Width - 20, 15);
            toastPanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            this.Controls.Add(toastPanel);
            toastPanel.BringToFront();

            Timer closeTimer = new Timer { Interval = 2500 };
            closeTimer.Tick += (s, e) =>
            {
                closeTimer.Stop();
                closeTimer.Dispose();
                this.Controls.Remove(toastPanel);
                toastPanel.Dispose();
            };
            closeTimer.Start();
        }
        #endregion
    }
}
