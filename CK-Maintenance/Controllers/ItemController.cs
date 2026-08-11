using CK_Maintenance.Models.TopSoft;
using CK_Maintenance.Repo.Item;
using CK_Maintenance.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace CK_Maintenance.Controllers
{
    public class ItemController : BaseController
    {
        private readonly IItemRepo _ItemRepo;
        private readonly SalesData _SalesData;
        public ItemController(IItemRepo ItemRepo, SalesData salesData)
        {
            _ItemRepo = ItemRepo;
            _SalesData = salesData;
        }
        // Create
        public async Task<IActionResult> CreateItemCode()
        {
            ViewBag.VBMaxCode = await _ItemRepo.GetMaxCode();
            var data = TempData["SuccessMessage"];
            if (data != null)
            {
                TempData["SuccessMessage"] = "success";
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateItemCode(CkMaintItem Item)
        {
            if (Item.Code > 0)
            {
                await _ItemRepo.AddItemCodeAsync(Item);
                TempData["SuccessMessage"] = "success";
            }
             return RedirectToAction("CreateItemCode", "Item");
        }
        // Read (Get by ID)
        [HttpGet]
        public async Task<IActionResult> EditItem(int id)
        {
            var Item = await _ItemRepo.GetItemCodeByIdAsync(id);
            TempData["SuccessMessage"] = "success";
            return View(Item);
        }
        // Read (Get all)
        [HttpGet]
        public IActionResult GetAllItemCodes()
        {
            var Items = _ItemRepo.GetAllItemCodes();
            var data = TempData["SuccessMessage"];
            var check = TempData["Check"];
            if (check != null)
            {
                TempData["Check"] = "T";
            }
            if (data != null)
            {
                TempData["SuccessMessage"] = "success";
            }
            return View(Items);
        }
        // Update
        [HttpPost]
        public async Task<IActionResult> UpdateItemCode(int id, CkMaintItem Item)
        {
            try
            {
                await _ItemRepo.UpdateItemCodeAsync(Item);
                return RedirectToAction("GetAllItemCodes", "Item");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
        public async Task<IActionResult> DeleteItemCode(int id)
        {
            bool Check = await _ItemRepo.CheckTransactions(id);
            if (Check)
            {
                TempData["Check"] = "T";
                return RedirectToAction("GetAllItemCodes", "Item");
            }
            try
            {
                await _ItemRepo.DeleteItemCodeAsync(id);
                return RedirectToAction("GetAllItemCodes", "Item");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
