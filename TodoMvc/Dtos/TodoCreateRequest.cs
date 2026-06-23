using System.ComponentModel.DataAnnotations;

namespace TodoMvc.Dtos;

/// <summary>
/// 新增待辦事項的請求 DTO，只接收使用者能填寫的欄位，
/// 避免直接用 Entity 進行模型繫結（防止 over-posting，例如偽造 Id / IsDone / CreatedAt 等）。
/// </summary>
public class TodoCreateRequest
{
    /// <summary>
    /// 待辦事項標題
    /// </summary>
    [Required(ErrorMessage = "請輸入標題")]
    [StringLength(100, ErrorMessage = "標題不可超過 100 個字")]
    public string Title { get; set; } = string.Empty;
}
