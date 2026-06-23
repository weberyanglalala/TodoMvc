using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoMvc.Data;
using TodoMvc.Dtos;
using TodoMvc.Models;
using TodoMvc.ViewModels;

namespace TodoMvc.Controllers;

// 控制器名稱 = Todos → 預設會去找 Views/Todos/ 資料夾底下的 View
public class TodosController : Controller
{
    private readonly AppDbContext _db;

    // 透過建構式注入（DI）拿到資料庫
    public TodosController(AppDbContext db)
    {
        _db = db;
    }

    // GET /Todos  → 顯示清單（只撈出「沒被軟刪除」的資料）
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        // 在資料庫端就只投影出 View 需要的欄位，避免過度暴露資料
        var todos = await _db.Todos
            .Where(t => t.DeletedAt == null)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TodoViewModel
            {
                Id = t.Id,
                Title = t.Title,
                IsDone = t.IsDone,
                CreatedAt = t.CreatedAt
            })
            .ToListAsync();

        // 沒寫 View("Index") 也可以，框架會自動找 Views/Todos/Index.cshtml
        return View(todos);
    }

    // POST /Todos/Create  → 新增一筆（資料來自 Modal 裡的表單）
    [HttpPost]
    [ValidateAntiForgeryToken]   // 搭配表單的防偽 token，擋掉 CSRF
    public async Task<IActionResult> Create(TodoCreateRequest request)
    {
        if (!ModelState.IsValid)
        {
            // 驗證失敗：把錯誤訊息塞進 TempData，導回清單頁顯示（PRG 模式）
            TempData["ErrorMessage"] = string.Join("；", ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage));
            return RedirectToAction(nameof(Index));
        }

        // 由 DTO 映射成 Entity，內部欄位（時間戳等）一律由伺服器決定
        var todo = new Todo
        {
            Title = request.Title,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _db.Todos.Add(todo);
        await _db.SaveChangesAsync();

        // 新增完導回清單頁（PRG 模式：避免重新整理時重複送出）
        return RedirectToAction(nameof(Index));
    }

    // POST /Todos/ToggleDone/5  → 切換「完成 / 未完成」
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleDone(int id)
    {
        var todo = await _db.Todos.FindAsync(id);
        if (todo is null || todo.DeletedAt != null)
        {
            TempData["ErrorMessage"] = "找不到該待辦事項，可能已被刪除。";
            return RedirectToAction(nameof(Index));
        }

        todo.IsDone = !todo.IsDone;
        todo.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // POST /Todos/Delete/5  → 軟刪除（只設定 DeletedAt，資料還留在資料庫）
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var todo = await _db.Todos.FindAsync(id);
        if (todo is null || todo.DeletedAt != null)
        {
            TempData["ErrorMessage"] = "找不到該待辦事項，可能已被刪除。";
            return RedirectToAction(nameof(Index));
        }

        todo.DeletedAt = DateTime.UtcNow;   // ← 軟刪除的重點
        todo.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}