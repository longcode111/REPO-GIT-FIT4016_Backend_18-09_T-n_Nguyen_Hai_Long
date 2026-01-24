using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryWeb.Models;

public class BorrowingsController : Controller {
    private readonly AppDbContext _db = new AppDbContext();

    // Hiển thị danh sách 25 lượt mượn (Câu 2)
    public IActionResult Index() {
        var list = _db.borrowings.Include(b => b.book).ToList();
        return View(list);
    }

    // Giao diện tạo mới
    public IActionResult Create() {
        ViewBag.Books = _db.books.ToList();
        return View();
    }

    // Xử lý tạo mới với Validation Email Duy Nhất
    [HttpPost]
    public IActionResult Create(Borrowing newBorrow) {
        // Kiểm tra xem email đã tồn tại chưa
        bool emailExists = _db.borrowings.Any(b => b.borrower_email == newBorrow.borrower_email);
        
        if (emailExists) {
            ModelState.AddModelError("borrower_email", "Email này đã tồn tại trong hệ thống!");
        }

        if (ModelState.IsValid) {
            _db.borrowings.Add(newBorrow);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
        
        ViewBag.Books = _db.books.ToList();
        return View(newBorrow);
    }

    // Chức năng Xóa (Để đủ bộ CRUD 6 điểm)
    public IActionResult Delete(int id) {
        var item = _db.borrowings.Find(id);
        if (item != null) {
            _db.borrowings.Remove(item);
            _db.SaveChanges();
        }
        return RedirectToAction("Index");
    }
}