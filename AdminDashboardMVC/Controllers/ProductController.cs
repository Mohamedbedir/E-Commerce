using AdminDashboardMVC.Helpers;
using AdminDashboardMVC.Models;
using AutoMapper;
using E_Commerce.Core;
using E_Commerce.Core.Entities.Product;
using E_Commerce.Core.Spcefication.ProductSpce;
using E_Commerce.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Net.NetworkInformation;

namespace AdminDashboardMVC.Controllers
{
	public class ProductController : Controller
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public ProductController(IUnitOfWork unitOfWork,IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }
        public async Task<IActionResult> Index(string searchInput)
        {
			
			if (string.IsNullOrEmpty(searchInput))
			{
				var spec = new ProductSpecMVc();
				var products = await unitOfWork.Repository<Product>().GetAllSpec(spec);
				var ProductsMapped = mapper.Map<IReadOnlyList<Product>, IReadOnlyList<ProductViewModel>>(products);
				return View(ProductsMapped);
			}
			else
			{
				var spec = new ProductSpecMVc(searchInput);
				var product = await unitOfWork.Repository<Product>().GetEntitySpec(spec);

				if (product is not null)
				{
					var maping = new ProductViewModel()
					{
						//Id = product.Id,
						Name = product.Name,
						PictureUrl = product.PictureURL,
						Description = product.Description,
						Price = product.Price,
						ProductBrand = product.Brand.Name,
						ProductCategory = product.Category.Name,
					};
					List<ProductViewModel> productmap = new List<ProductViewModel>() { maping };

                    return View(productmap);
                }
                else
				{
                    List<ProductViewModel> productmap = new List<ProductViewModel>() { };
                    return View(productmap);
				}
			}

		}

        public async Task<IActionResult> Search(string searchInput)
        {

            if (string.IsNullOrEmpty(searchInput))
            {
                var spec = new ProductSpecMVc();
                var products = await unitOfWork.Repository<Product>().GetAllSpec(spec);
                var ProductsMapped = mapper.Map<IReadOnlyList<Product>, IReadOnlyList<ProductViewModel>>(products);
                return PartialView("TablePartialView",ProductsMapped);
            }
            else
            {
                var spec = new ProductSpecMVc(searchInput);
                var product = await unitOfWork.Repository<Product>().GetEntitySpec(spec);

                if (product is not null)
                {
                    var maping = new ProductViewModel()
                    {
                        //Id = product.Id,
                        Name = product.Name,
                        PictureUrl = product.PictureURL,
                        Description = product.Description,
                        Price = product.Price,
                        ProductBrand = product.Brand.Name,
                        ProductCategory = product.Category.Name,
                    };
                    List<ProductViewModel> productmap = new List<ProductViewModel>() { maping };

                    return View("TablePartialView", productmap);
                }
                else
                {
                    List<ProductViewModel> productmap = new List<ProductViewModel>() { };
                    return View("TablePartialView",productmap);
                }
            }

        }

        public IActionResult Create() 
		{
			return View(); 
		}
		[HttpPost]
		public async Task<IActionResult> Create(ProductViewModel model)
		{
			if (ModelState.IsValid)
			{
				if(model.Image != null)
				{
					model.PictureUrl = PictureSetting.UploadFile(model.Image, "Products");
				}
				else
					model.PictureUrl = "images/products/hat-react2.png";

				var mappedProduct = mapper.Map<ProductViewModel, Product>(model);

				await unitOfWork.Repository<Product>().AddAsync(mappedProduct);
				await unitOfWork.CompleteAsync();

				return RedirectToAction("Index");
			}
			else
			{
				var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
				foreach(var error in errors)
				{
					Console.WriteLine(error);
				}
                return View(model);
            }
			
		}

		public async Task<IActionResult> Edit(int id)
		{
			var product = await unitOfWork.Repository<Product>().GetEntityByIdAsync(id);

			var mappedProduct = mapper.Map<Product, ProductViewModel>(product);

			return View(mappedProduct);
		}

		[HttpPost]

		public async Task<IActionResult> Edit(int id, ProductViewModel model)
		{
			if (id != model.Id)
				return NotFound();

			if (ModelState.IsValid)
			{
				if(model.Image !=null)
				{
					if(model.PictureUrl != null)
					{
						PictureSetting.DeleteFile(model.PictureUrl);
						model.PictureUrl = PictureSetting.UploadFile(model.Image, "Products");
					}
					else
					{
						model.PictureUrl = PictureSetting.UploadFile(model.Image, "Products");
					}
					var mappedProduct = mapper.Map<ProductViewModel, Product>(model);

					unitOfWork.Repository<Product>().UpdateAsync(mappedProduct);

					var result = await unitOfWork.CompleteAsync();

					if (result > 0)
						return RedirectToAction("Index");

				}
			}
			return View(model);
		}


		public async Task<IActionResult> Delete(int id)
        {
            var product = await unitOfWork.Repository<Product>().GetEntityByIdAsync(id);

            var mappedProduct = mapper.Map<Product, ProductViewModel>(product);

            return View(mappedProduct);
        }

        [HttpPost]

        public async Task<IActionResult> Delete(int id, ProductViewModel model)
        {
            if (id != model.Id)
                return NotFound();

            try
            {
                var product = await unitOfWork.Repository<Product>().GetEntityByIdAsync(id);

                if (product.PictureURL != null)
                    PictureSetting.DeleteFile(product.PictureURL);

                unitOfWork.Repository<Product>().DeleteAsync(product);

                await unitOfWork.CompleteAsync();
                return RedirectToAction("Index");
            }
            catch (System.Exception)
            {

                return View(model);
            }
        }

    }
}
