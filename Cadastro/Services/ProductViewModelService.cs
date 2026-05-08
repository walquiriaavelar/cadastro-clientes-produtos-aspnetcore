using AutoMapper;
using Cadastro.Domain.Entities;
using Cadastro.Domain.Interfaces;
using Cadastro.Interfaces;
using Cadastro.ViewModels;
using System.Collections.Generic;
using System.Linq;

namespace Cadastro.Services
{
    public class ProductViewModelService : IProductViewModelService
    {
        private readonly IProductRepository _productRepository;
        private readonly IClientRepository _clientRepository;
        private readonly IMapper _mapper;

        public ProductViewModelService(
            IProductRepository productRepository,
            IClientRepository clientRepository,
            IMapper mapper)
        {
            _productRepository = productRepository;
            _clientRepository = clientRepository;
            _mapper = mapper;
        }

        public void Delete(int id)
        {
            _productRepository.Delete(id);
        }

        public ProductViewModel Get(int id)
        {
            var entity = _productRepository.Get(id);

            if (entity == null)
                return null;

            var viewModel = _mapper.Map<ProductViewModel>(entity);

            var client = _clientRepository.Get(entity.IdClient);
            viewModel.ClientName = client != null ? client.Name : string.Empty;

            return viewModel;
        }

        public IEnumerable<ProductViewModel> GetAll()
        {
            var list = _productRepository.GetAll();

            if (list == null)
                return new ProductViewModel[] { };

            var viewModels = _mapper.Map<IEnumerable<ProductViewModel>>(list).ToList();

            foreach (var viewModel in viewModels)
            {
                var client = _clientRepository.Get(viewModel.IdClient);
                viewModel.ClientName = client != null ? client.Name : string.Empty;
            }

            return viewModels;
        }

        public void Insert(ProductViewModel viewModel)
        {
            if (viewModel.DataCadastro == DateTime.MinValue)
                viewModel.DataCadastro = DateTime.Now;

            var entity = _mapper.Map<Product>(viewModel);
            _productRepository.Insert(entity);
        }

        public void Update(ProductViewModel viewModel)
        {
            if (viewModel.DataCadastro == DateTime.MinValue)
                viewModel.DataCadastro = DateTime.Now;

            var entity = _mapper.Map<Product>(viewModel);
            _productRepository.Update(entity);
        }
    }
}