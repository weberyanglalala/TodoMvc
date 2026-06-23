using System.ComponentModel.DataAnnotations;

namespace TodoMvc.Models;

public class Todo
{
    /// <summary>
    /// 待辦事項的唯一識別碼
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// 待辦事項標題
    /// </summary>
    [StringLength(100)] public string Title { get; set; } = string.Empty;
    /// <summary>
    /// 是否已完成
    /// </summary>
    public bool IsDone { get; set; }
    /// <summary>
    /// 建立時間
    /// </summary>
    public DateTime CreatedAt { get; set; }
    /// <summary>
    /// 更新時間
    /// </summary>
    public DateTime UpdatedAt { get; set; }
    /// <summary>
    /// 刪除時間（軟刪除）
    /// </summary>
    public DateTime? DeletedAt { get; set; }
}