namespace TodoMvc.ViewModels;

/// <summary>
/// 顯示待辦清單用的 ViewModel，只暴露 View 真正需要的欄位，
/// 避免直接把 Entity（含 UpdatedAt / DeletedAt 等內部欄位）回傳給前端。
/// </summary>
public class TodoViewModel
{
    /// <summary>
    /// 待辦事項的唯一識別碼
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 待辦事項標題
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 是否已完成
    /// </summary>
    public bool IsDone { get; set; }

    /// <summary>
    /// 建立時間
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
