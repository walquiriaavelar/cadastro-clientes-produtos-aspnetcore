using Cadastro.Interfaces;
using Cadastro.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Cadastro.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductViewModelService _productViewModelService;
        private readonly IClientViewModelService _clientViewModelService;

        public ProductsController(
            IProductViewModelService productViewModelService,
            IClientViewModelService clientViewModelService)
        {
            _productViewModelService = productViewModelService;
            _clientViewModelService = clientViewModelService;
        }

        public ActionResult Index()
        {
            var list = _productViewModelService.GetAll();
            return View(list);
        }

        public ActionResult Details(int id)
        {
            var viewModel = _productViewModelService.Get(id);
            return View(viewModel);
        }

        public ActionResult Create()
        {
            LoadClients();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductViewModel viewModel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _productViewModelService.Insert(viewModel);
                    return RedirectToAction(nameof(Index));
                }

                LoadClients(viewModel.IdClient);
                return View(viewModel);
            }
            catch
            {
                LoadClients(viewModel.IdClient);
                return View(viewModel);
            }
        }

        public ActionResult Edit(int id)
        {
            var viewModel = _productViewModelService.Get(id);

            if (viewModel == null)
                return NotFound();

            LoadClients(viewModel.IdClient);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, ProductViewModel viewModel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _productViewModelService.Update(viewModel);
                    return RedirectToAction(nameof(Index));
                }

                LoadClients(viewModel.IdClient);
                return View(viewModel);
            }
            catch
            {
                LoadClients(viewModel.IdClient);
                return View(viewModel);
            }
        }

        public ActionResult Delete(int id)
        {
            var viewModel = _productViewModelService.Get(id);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _productViewModelService.Delete(id);
                    return RedirectToAction(nameof(Index));
                }

                var viewModel = _productViewModelService.Get(id);
                return View(viewModel);
            }
            catch
            {
                var viewModel = _productViewModelService.Get(id);
                return View(viewModel);
            }
        }

        private void LoadClients(int? selectedClientId = null)
        {
            ViewBag.Clients = new SelectList(
                _clientViewModelService.GetAll(),
                "Id",
                "Name",
                selectedClientId
            );
        }
    }
}