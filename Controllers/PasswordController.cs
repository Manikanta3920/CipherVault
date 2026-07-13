using CipherVault.Interfaces.Services;
using CipherVault.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

namespace CipherVault.Controllers
{
    [Authorize]
    public class PasswordController : Controller
    {
        private readonly IPasswordService _passwordService;
        private readonly ICategoryService _categoryService;
        private readonly ICurrentUserService _currentUserService;
        private readonly IExportService _exportService;

        public PasswordController(IPasswordService passwordService, ICategoryService categoryService, ICurrentUserService currentUserService, IExportService exportService)
        {
            _passwordService = passwordService;
            _categoryService = categoryService;
            _currentUserService = currentUserService;
            _exportService = exportService;
        }

        // Display all passwords
        public async Task<IActionResult> Index()
        {
            var passwords = await _passwordService.GetAllPasswordsAsync();

            return View(passwords);
        }

        public async Task<IActionResult> Export()
        {
            var fileBytes = await _exportService.ExportPasswordAsync(_currentUserService.UserId);

            string fileName = $"Passwords_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

            return File(fileBytes, "text/csv", fileName);
        }

        // GET
        public async Task<IActionResult> Create()
        {
            var model = new PasswordViewModel();

            var categories = await _categoryService.GetAllCategoriesAsync();

            model.Categories = categories.Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.CategoryName
            });

            return View(model);
        }

        // POST
        [HttpPost]
        public async Task<IActionResult> Create(PasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _passwordService.AddPasswordAsync(model);

            return RedirectToAction(nameof(Index));
        }

        // GET
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _passwordService.GetPasswordByIdAsync(id);

            if (model == null)
                return NotFound();

            var categories = await _categoryService.GetAllCategoriesAsync();

            model.Categories = categories.Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.CategoryName
            });

            return View(model);
        }

        // POST
        [HttpPost]
        public async Task<IActionResult> Edit(PasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _categoryService.GetAllCategoriesAsync();

                model.Categories = categories.Select(c => new SelectListItem
                {
                    Value = c.CategoryId.ToString(),
                    Text = c.CategoryName
                });

                return View(model);
            }

            await _passwordService.UpdatePasswordAsync(model);

            return RedirectToAction(nameof(Index));
        }

        // GET
        public async Task<IActionResult> Delete(int id)
        {
            var password = await _passwordService.GetPasswordByIdAsync(id);

            if (password == null)
                return NotFound();

            return View(password);
        }

        // POST
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _passwordService.DeletePasswordAsync(id);

            return RedirectToAction(nameof(Index));
        }
    }
}