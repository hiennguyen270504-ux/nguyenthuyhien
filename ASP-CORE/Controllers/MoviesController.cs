
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using System.Text;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

using MSSV_HoVaTen.Data;
using MSSV_HoVaTen.Extension;
using MSSV_HoVaTen.Models;

namespace _87241020371_NguyenThuyHien.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        public MoviesController(
            ApplicationDbContext context,
            IWebHostEnvironment env,
            IConfiguration config)
        {
            _context = context;
            _env = env;
            _config = config;
        }

        // Lưu file ảnh vào wwwroot/images
        private async Task<string> SaveImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return null;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }
                .Contains(ext))
                return null;

            var folder = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid().ToString("N") + ext;

            using var stream = System.IO.File.Create(
                Path.Combine(folder, fileName));

            await file.CopyToAsync(stream);

            return "/images/" + fileName;
        }

        // GET: Movies
        public async Task<IActionResult> Index()
        {
            var movies = _context.Movies
                .Include(m => m.GenreObj);

            return View(await movies.ToListAsync());
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (movie == null)
                return NotFound();

            return View(movie);
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            ViewData["GenreID"] = new SelectList(
                _context.Genres, "ID", "Name");

            return View();
        }

        // POST: Movies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie)
        {
            if (ModelState.IsValid)
            {
                movie.PicturePath =
                    await SaveImageAsync(movie.PictureUpload)
                    ?? "/images/noimage.jpg";

                _context.Add(movie);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["GenreID"] = new SelectList(
                _context.Genres, "ID", "Name", movie.GenreID);

            return View(movie);
        }

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var movie = await _context.Movies.FindAsync(id);

            if (movie == null)
                return NotFound();

            ViewData["GenreID"] = new SelectList(
                _context.Genres, "ID", "Name", movie.GenreID);

            return View(movie);
        }

        // POST: Movies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movie movie)
        {
            if (id != movie.ID)
                return NotFound();

            movie.Genre = movie.GenreID?.ToString();

            ModelState.Remove(nameof(Movie.Genre));

            if (movie.PictureUpload != null &&
                movie.PictureUpload.Length > 0)
            {
                var ext = Path.GetExtension(
                    movie.PictureUpload.FileName).ToLowerInvariant();

                var allowedExtensions = new[]
                {
                    ".jpg", ".jpeg", ".png", ".gif", ".webp"
                };

                if (!allowedExtensions.Contains(ext))
                {
                    ModelState.AddModelError(
                        nameof(Movie.PictureUpload),
                        "Vui lòng chọn ảnh JPG, JPEG, PNG, GIF hoặc WEBP."
                    );
                }
            }

            if (ModelState.IsValid)
            {
                var existingMovie = await _context.Movies
                    .FirstOrDefaultAsync(m => m.ID == id);

                if (existingMovie == null)
                    return NotFound();

                try
                {
                    if (movie.PictureUpload != null &&
                        movie.PictureUpload.Length > 0)
                    {
                        var newPath = await SaveImageAsync(
                            movie.PictureUpload);

                        if (newPath == null)
                        {
                            ModelState.AddModelError(
                                nameof(Movie.PictureUpload),
                                "Không thể lưu ảnh. Vui lòng kiểm tra lại file."
                            );

                            ViewData["GenreID"] = new SelectList(
                                _context.Genres,
                                "ID",
                                "Name",
                                movie.GenreID
                            );

                            return View(movie);
                        }

                        existingMovie.PicturePath = newPath;
                    }

                    existingMovie.Title = movie.Title;
                    existingMovie.Summary = movie.Summary;
                    existingMovie.ReleaseDate = movie.ReleaseDate;
                    existingMovie.GenreID = movie.GenreID;
                    existingMovie.Genre = movie.Genre;
                    existingMovie.Price = movie.Price;
                    existingMovie.Rated = movie.Rated;

                    await _context.SaveChangesAsync();

                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovieExists(movie.ID))
                        return NotFound();

                    throw;
                }
            }

            ViewData["GenreID"] = new SelectList(
                _context.Genres,
                "ID",
                "Name",
                movie.GenreID
            );

            return View(movie);
        }

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (movie == null)
                return NotFound();

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);

            if (movie != null)
            {
                _context.Movies.Remove(movie);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Kiểm tra phim có tồn tại không
        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.ID == id);
        }

        // Thêm phim vào giỏ hàng
        public ActionResult AddToCart(int id)
        {
            var movie = _context.Movies
                .FirstOrDefault(x => x.ID == id);

            if (movie == null)
                return RedirectToAction(nameof(Index));

            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

            if (hoaDon == null)
            {
                hoaDon = new HoaDon();
            }

            var chiTietHoaDon = hoaDon.ChiTietHoaDons
                .FirstOrDefault(x => x.MaMovie == id);

            if (chiTietHoaDon == null)
            {
                chiTietHoaDon = new ChiTietHoaDon
                {
                    MaMovie = id,
                    MovieObj = movie,
                    SoLuong = 1
                };

                hoaDon.ChiTietHoaDons.Add(chiTietHoaDon);
            }
            else
            {
                chiTietHoaDon.SoLuong++;
            }

            hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x =>
                x.SoLuong * x.MovieObj.Price);

            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);

            return View(hoaDon);
        }

        // Xóa phim khỏi giỏ hàng
        public ActionResult RemoveFromCart(int maMovies)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

            if (hoaDon == null)
                return RedirectToAction(nameof(Index));

            var chiTietHoaDon = hoaDon.ChiTietHoaDons
                .FirstOrDefault(x => x.MaMovie == maMovies);

            if (chiTietHoaDon != null)
            {
                hoaDon.ChiTietHoaDons.Remove(chiTietHoaDon);
            }

            hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x =>
                x.SoLuong * x.MovieObj.Price);

            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);

            return View("AddToCart", hoaDon);
        }

      // GET: Checkout
public ActionResult Checkout()
{
    var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

    if (hoaDon == null || hoaDon.ChiTietHoaDons.Count == 0)
        return RedirectToAction(nameof(Index));

    ViewBag.HoaDon = hoaDon;

    return View(new ShippingDetail());
}

     // POST: Checkout
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<ActionResult> Checkout(
    ShippingDetail detail,
    string phuongThucThanhToan)
{
    var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

    if (hoaDon == null || hoaDon.ChiTietHoaDons.Count == 0)
    {
        ModelState.AddModelError(
            "",
            "Giỏ hàng đang trống. Vui lòng chọn phim trước khi thanh toán."
        );

        return RedirectToAction(nameof(Index));
    }

    // Kiểm tra phương thức thanh toán
    if (phuongThucThanhToan != "ChuyenKhoan" &&
        phuongThucThanhToan != "TrucTuyen")
    {
        ModelState.AddModelError(
            "",
            "Vui lòng chọn phương thức thanh toán hợp lệ."
        );
    }

    if (!ModelState.IsValid)
    {
        ViewBag.HoaDon = hoaDon;
        return View(detail);
    }

    // Thông tin đơn hàng
    detail.Address = "Không áp dụng - mua phim trực tuyến";
    detail.ReleaseDate = DateTime.Now;

    var order = new HoaDon
    {
        NgayLap = DateTime.Now,
        TongTien = hoaDon.TongTien,
        PhuongThucThanhToan = phuongThucThanhToan
    };

    foreach (var ct in hoaDon.ChiTietHoaDons)
    {
        order.ChiTietHoaDons.Add(new ChiTietHoaDon
        {
            MaMovie = ct.MaMovie,
            SoLuong = ct.SoLuong
        });
    }

    _context.HoaDons.Add(order);
    _context.ShippingDetails.Add(detail);

    await _context.SaveChangesAsync();

    // Tạo nội dung email
    Func<string, string> enc =
        System.Net.WebUtility.HtmlEncode;

    string paymentName = phuongThucThanhToan == "ChuyenKhoan"
        ? "Chuyển khoản ngân hàng"
        : "Thanh toán trực tuyến";

    StringBuilder body = new StringBuilder()
        .AppendLine("<h3>MOVIESTORE - XÁC NHẬN ĐƠN HÀNG</h3>")
        .AppendLine("<hr />")
        .AppendLine("<p>Danh sách phim đã đặt:</p><ul>");

    foreach (var ct in hoaDon.ChiTietHoaDons)
    {
        var subtotal = ct.MovieObj.Price * ct.SoLuong;

        body.AppendLine(
            $"<li>{ct.SoLuong} x {enc(ct.MovieObj.Title)} - Thành tiền: {subtotal:N0} VNĐ</li>"
        );
    }

    body.AppendLine("</ul>")
        .AppendLine(
            $"<p><strong>Tổng tiền: {hoaDon.TongTien:N0} VNĐ</strong></p>"
        )
        .AppendLine($"<p>Phương thức thanh toán: {paymentName}</p>")
        .AppendLine("<hr />")
        .AppendLine("<h3>Thông tin người mua:</h3>")
        .AppendLine($"<p>Họ và tên: {enc(detail.Name)}<br/>")
        .AppendLine($"Email: {enc(detail.Email)}<br/>")
        .AppendLine($"Số điện thoại: {enc(detail.Mobile)}</p>");

    var gmail = _config["Email:Address"];
    var appPassword = _config["Email:AppPassword"];

    try
    {
        await EmailServiceNew.SendMailGoogleSmtp(
            gmail,
            detail.Email,
            "Xác nhận đơn hàng MovieStore",
            body.ToString(),
            gmail,
            appPassword
        );
    }
    catch (Exception)
    {
        // Đơn hàng đã được lưu trong database.
        // Lỗi gửi email không làm mất đơn hàng.
    }

       HttpContext.Session.Remove("HoaDon");

    return View("CheckoutCompleted");
}
    } // Đóng class MoviesController
}     // Đóng namespace

