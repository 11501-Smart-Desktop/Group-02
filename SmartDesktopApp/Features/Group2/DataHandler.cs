using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using Newtonsoft.Json;

namespace SmartDesktopApp.Features.Group02
{
    /// <summary>
    /// 第 2 組資料存取實作類別（僅負責 JSON 檔案讀寫與防呆，不處理 UI 與業務運算）
    /// </summary>
    public class DataHandler : IDataHandler
    {
        private readonly string _dataFolder;
        private readonly string _quotesFilePath;
        private readonly string _recordsFilePath;
        private readonly string _dailyCheckInsFilePath;

        /// <summary>
        /// 建構子：初始化第 2 組專屬資料夾與三個 JSON 檔案路徑
        /// </summary>
        public DataHandler()
        {
            // 使用程式執行所在目錄，避免因為工作目錄切換導致讀寫路徑錯誤
            _dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Group02");
            _quotesFilePath = Path.Combine(_dataFolder, "g02_quotes.json");
            _recordsFilePath = Path.Combine(_dataFolder, "g02_focus_records.json");
            _dailyCheckInsFilePath = Path.Combine(_dataFolder, "g02_daily_checkins.json");
        }

        /// <summary>
        /// 讀取激勵小語清單（若檔案不存在、為空或格式損毀，安全回傳預設小語清單）
        /// </summary>
        /// <returns>激勵小語集合</returns>
        public List<MotivationalQuote> LoadQuotes()
        {
            try
            {
                // 防呆 1：檔案不存在時，安全回傳內建預設小語，避免回傳空值導致抽籤報錯
                if (!File.Exists(_quotesFilePath))
                {
                    return GetDefaultQuotes();
                }

                string json = File.ReadAllText(_quotesFilePath, Encoding.UTF8);

                // 防呆 2：檔案為空白時，安全回傳預設小語
                if (string.IsNullOrWhiteSpace(json))
                {
                    return GetDefaultQuotes();
                }

                List<MotivationalQuote> quotes = JsonConvert.DeserializeObject<List<MotivationalQuote>>(json);

                // 防呆 3：若反序列化為 null 或清單為 0 筆，安全回傳預設小語
                if (quotes == null || quotes.Count == 0)
                {
                    return GetDefaultQuotes();
                }

                return quotes;
            }
            catch (Exception ex)
            {
                // 防呆 4：JSON 格式損毀或讀檔失敗時不當機，記錄除錯訊息並回傳預設小語
                Debug.WriteLine($"[Group02 DataHandler] LoadQuotes Error: {ex.Message}");
                return GetDefaultQuotes();
            }
        }

        /// <summary>
        /// 依指定日期取得當日專注統計紀錄（若無紀錄或檔案異常，防呆回傳預設新物件）
        /// </summary>
        /// <param name="date">查詢日期字串（格式：yyyy-MM-dd）</param>
        /// <returns>當日統計物件</returns>
        public DailyCheckIn GetTodayCheckIn(string date)
        {
            string safeDate = string.IsNullOrWhiteSpace(date)
                ? DateTime.Today.ToString("yyyy-MM-dd")
                : date.Trim();

            try
            {
                List<DailyCheckIn> checkIns = LoadDailyCheckInsSafe();

                // 搜尋符合指定日期的統計資料
                DailyCheckIn found = checkIns.Find(c =>
                    c != null && string.Equals(c.Date, safeDate, StringComparison.Ordinal));

                if (found != null)
                {
                    return found;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Group02 DataHandler] GetTodayCheckIn Error: {ex.Message}");
            }

            // 防呆：找不到該日紀錄或發生異常時，安全回傳初始化為 0 的新物件
            return new DailyCheckIn
            {
                Date = safeDate,
                FocusCount = 0,
                TotalMinutes = 0
            };
        }

        /// <summary>
        /// 儲存單次專注打卡紀錄至 g02_focus_records.json
        /// </summary>
        /// <param name="record">專注紀錄物件</param>
        /// <returns>是否儲存成功</returns>
        public bool SaveFocusRecord(FocusRecord record)
        {
            // 防呆：傳入 null 物件則拒絕寫入
            if (record == null)
            {
                return false;
            }

            try
            {
                EnsureDirectoryExists();

                // 先安全讀取既有紀錄，再附加新紀錄，維持完整合法 JSON 陣列
                List<FocusRecord> records = LoadFocusRecordsSafe();
                records.Add(record);

                string json = JsonConvert.SerializeObject(records, Formatting.Indented);
                File.WriteAllText(_recordsFilePath, json, Encoding.UTF8);
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Group02 DataHandler] SaveFocusRecord Error: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 更新每日專注統計資料至 g02_daily_checkins.json（若該日期尚無紀錄則新增）
        /// </summary>
        /// <param name="checkIn">每日統計物件</param>
        /// <returns>是否更新成功</returns>
        public bool UpdateDailyCheckIn(DailyCheckIn checkIn)
        {
            // 防呆：物件為 null 或缺少日期鍵值時不寫入
            if (checkIn == null || string.IsNullOrWhiteSpace(checkIn.Date))
            {
                return false;
            }

            try
            {
                EnsureDirectoryExists();

                List<DailyCheckIn> checkIns = LoadDailyCheckInsSafe();

                int existingIndex = checkIns.FindIndex(c =>
                    c != null && string.Equals(c.Date, checkIn.Date, StringComparison.Ordinal));

                if (existingIndex >= 0)
                {
                    // 已有該日紀錄 -> 覆蓋更新
                    checkIns[existingIndex] = checkIn;
                }
                else
                {
                    // 尚無該日紀錄 -> 新增一筆
                    checkIns.Add(checkIn);
                }

                string json = JsonConvert.SerializeObject(checkIns, Formatting.Indented);
                File.WriteAllText(_dailyCheckInsFilePath, json, Encoding.UTF8);
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Group02 DataHandler] UpdateDailyCheckIn Error: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 內部輔助：安全讀取所有單次專注紀錄（含不存在、空檔、JSON 損毀防呆）
        /// </summary>
        private List<FocusRecord> LoadFocusRecordsSafe()
        {
            try
            {
                if (!File.Exists(_recordsFilePath))
                {
                    return new List<FocusRecord>();
                }

                string json = File.ReadAllText(_recordsFilePath, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<FocusRecord>();
                }

                List<FocusRecord> records = JsonConvert.DeserializeObject<List<FocusRecord>>(json);
                return records ?? new List<FocusRecord>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Group02 DataHandler] LoadFocusRecordsSafe Error: {ex.Message}");
                return new List<FocusRecord>();
            }
        }

        /// <summary>
        /// 內部輔助：安全讀取所有每日統計紀錄（含不存在、空檔、JSON 損毀防呆）
        /// </summary>
        private List<DailyCheckIn> LoadDailyCheckInsSafe()
        {
            try
            {
                if (!File.Exists(_dailyCheckInsFilePath))
                {
                    return new List<DailyCheckIn>();
                }

                string json = File.ReadAllText(_dailyCheckInsFilePath, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<DailyCheckIn>();
                }

                List<DailyCheckIn> checkIns = JsonConvert.DeserializeObject<List<DailyCheckIn>>(json);
                return checkIns ?? new List<DailyCheckIn>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Group02 DataHandler] LoadDailyCheckInsSafe Error: {ex.Message}");
                return new List<DailyCheckIn>();
            }
        }

        /// <summary>
        /// 內部輔助：當 g02_quotes.json 遺失或損毀時提供的預設激勵小語清單
        /// </summary>
        private List<MotivationalQuote> GetDefaultQuotes()
        {
            return new List<MotivationalQuote>
            {
                new MotivationalQuote
                {
                    QuoteId = 1,
                    Content = "Focus on progress, not perfection.",
                    Author = "Unknown"
                },
                new MotivationalQuote
                {
                    QuoteId = 2,
                    Content = "Small daily improvements over time lead to stunning results.",
                    Author = "Robin Sharma"
                },
                new MotivationalQuote
                {
                    QuoteId = 3,
                    Content = "Stay present. One Pomodoro at a time.",
                    Author = "SmartDesktopApp"
                }
            };
        }

        /// <summary>
        /// 確保第 2 組資料夾存在，若不存在則自動建立
        /// </summary>
        private void EnsureDirectoryExists()
        {
            if (!Directory.Exists(_dataFolder))
            {
                Directory.CreateDirectory(_dataFolder);
            }
        }
    }
}