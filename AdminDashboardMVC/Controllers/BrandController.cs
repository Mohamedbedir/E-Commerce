using AdminDashboardMVC.Models;
using AutoMapper;
using E_Commerce.Core;
using E_Commerce.Core.Entities.Product;
using Microsoft.AspNetCore.Mvc;

namespace AdminDashboardMVC.Controllers
{
    public class BrandController : Controller
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public BrandController(IUnitOfWork unitOfWork ,IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }
        public async Task<IActionResult> Index()
        {
            var brands = await unitOfWork.Repository<ProductBrand>().GetAll();
            var ProductsMapped = mapper.Map<IReadOnlyList<ProductBrand>, IReadOnlyList<BrandViewModel>>(brands);
            return View(ProductsMapped);
        }

        public async Task<IActionResult> Create(BrandViewModel brand)
        {
            try
            {
                var ProductsMapped = mapper.Map<BrandViewModel, ProductBrand>(brand);
                await unitOfWork.Repository<ProductBrand>().AddAsync(ProductsMapped);
                await unitOfWork.CompleteAsync();
                return RedirectToAction("Index");
            }
            catch (System.Exception)
            {

                ModelState.AddModelError("Name", "Please Enter New Brand");
                return View("Index", await unitOfWork.Repository<ProductBrand>().GetAll());
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            var brand = await unitOfWork.Repository<ProductBrand>().GetEntityByIdAsync(id);

            unitOfWork.Repository<ProductBrand>().DeleteAsync(brand);

            await unitOfWork.CompleteAsync();

            return RedirectToAction("Index");
        }
    }
}
