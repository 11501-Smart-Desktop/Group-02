using System.Collections.Generic;

namespace SmartDesktopApp.Features.Group02
{
    /// <summary>
    /// 第 2 組資料存取介面契約（隔離 JSON/檔案讀寫實作與番茄鐘核心邏輯）
    /// </summary>
    public interface IDataHandler
    {
        /// <summary>
        /// 讀取激勵小語清單
        /// </summary>
        /// <returns>激勵小語集合</returns>
        List<MotivationalQuote> LoadQuotes();

        /// <summary>
        /// 依指定日期取得當日專注統計紀錄
        /// </summary>
        /// <param name="date">查詢日期字串（格式：yyyy-MM-dd）</param>
        /// <returns>當日統計物件（若無紀錄應由實作端防呆回傳新物件）</returns>
        DailyCheckIn GetTodayCheckIn(string date);

        /// <summary>
        /// 儲存單次專注打卡紀錄
        /// </summary>
        /// <param name="record">專注紀錄物件</param>
        /// <returns>是否儲存成功</returns>
        bool SaveFocusRecord(FocusRecord record);

        /// <summary>
        /// 更新每日專注統計資料
        /// </summary>
        /// <param name="checkIn">每日統計物件</param>
        /// <returns>是否更新成功</returns>
        bool UpdateDailyCheckIn(DailyCheckIn checkIn);
    }
}