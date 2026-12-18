using System;

namespace SmartDesktopApp.Features.Group02
{
    /// <summary>
    /// 番茄鐘計時器運作狀態列舉（供邏輯層與 UI 判斷狀態及對應語系 Key）
    /// </summary>
    public enum TimerState
    {
        /// <summary>待機中（尚未開始）</summary>
        Idle,
        /// <summary>專注工作中</summary>
        Working,
        /// <summary>休息中</summary>
        Resting,
        /// <summary>已暫停</summary>
        Paused
    }

    /// <summary>
    /// 激勵小語資料模型
    /// </summary>
    public class MotivationalQuote
    {
        /// <summary>
        /// 小語唯一編號
        /// </summary>
        public int QuoteId { get; set; } = 0;

        /// <summary>
        /// 小語內容
        /// </summary>
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// 作者或出處
        /// </summary>
        public string Author { get; set; } = string.Empty;
    }

    /// <summary>
    /// 單次專注打卡紀錄資料模型
    /// </summary>
    public class FocusRecord
    {
        /// <summary>
        /// 紀錄唯一識別碼
        /// </summary>
        public string RecordId { get; set; } = string.Empty;

        /// <summary>
        /// 紀錄日期（建議統一格式：yyyy-MM-dd）
        /// </summary>
        public string Date { get; set; } = string.Empty;

        /// <summary>
        /// 專注開始時間
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 專注結束時間
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 本次完成後抽到的激勵小語編號
        /// </summary>
        public int QuoteId { get; set; } = 0;

        /// <summary>
        /// 是否完整完成本次專注（未中途重置或放棄）
        /// </summary>
        public bool IsCompleted { get; set; } = false;
    }

    /// <summary>
    /// 每日專注打卡統計資料模型
    /// </summary>
    public class DailyCheckIn
    {
        /// <summary>
        /// 統計日期（建議統一格式：yyyy-MM-dd）
        /// </summary>
        public string Date { get; set; } = string.Empty;

        /// <summary>
        /// 當日累積完成番茄鐘次數
        /// </summary>
        public int FocusCount { get; set; } = 0;

        /// <summary>
        /// 當日累積專注總分鐘數
        /// </summary>
        public int TotalMinutes { get; set; } = 0;
    }
}