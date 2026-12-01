using AutoMapper;
using ProductService.BusinessLogicLayer.DTO;
using ProductService.BusinessLogicLayer.ServiceContracts;
using ProductService.DataAccessLayer.Entities;
using ProductService.DataAccessLayer.RepositoryContracts;
using FluentValidation;
using FluentValidation.Results;
using System.Linq.Expressions;

namespace ProductService.BusinessLogicLayer.Services;

public class ProductsService : IProductsService
{
    private readonly IValidator<ProductAddRequest> _productAddRequestValidator;
    private readonly IValidator<ProductUpdateRequest> _productUpdateRequestValidator;
    private readonly IMapper _mapper;
    private readonly IProductsRepository _productsRepository;


    public ProductsService(IValidator<ProductAddRequest> productAddRequestValidator, 
                           IValidator<ProductUpdateRequest> productUpdateRequestValidator, 
                           IMapper mapper, 
                           IProductsRepository productsRepository)
    {
        _productAddRequestValidator = productAddRequestValidator;
        _productUpdateRequestValidator = productUpdateRequestValidator;
        _mapper = mapper;
        _productsRepository = productsRepository;
    }


    public async Task<ProductResponse?> AddProduct(ProductAddRequest productAddRequest)
    {
        if (productAddRequest == null)
        {
            throw new ArgumentNullException(nameof(productAddRequest));
        }

        //Validate the product using Fluent Validation
        ValidationResult validationResult = await _productAddRequestValidator.ValidateAsync(productAddRequest);

        // Check the validation result
        if (!validationResult.IsValid)
        {
            string errors = string.Join(", ", validationResult.Errors.Select(temp => temp.ErrorMessage)); //Error1, Error2, ...
            throw new ArgumentException(errors);
        }


        //Attempt to add product
        Product productInput = _mapper.Map<Product>(productAddRequest); //Map productAddRequest into 'Product' type (it invokes ProductAddRequestToProductMappingProfile)
        Product? addedProduct = await _productsRepository.AddProduct(productInput);

        if (addedProduct == null)
        {
            return null;
        }

        ProductResponse addedProductResponse = _mapper.Map<ProductResponse>(addedProduct); //Map addedProduct into 'ProductRepsonse' type (it invokes ProductToProductResponseMappingProfile)

        return addedProductResponse;
    }


    public async Task<bool> DeleteProduct(Guid productID)
    {
        var existingProduct = _productsRepository.GetProductByCondition(temp => temp.ProductID == productID);
        if(existingProduct == null) return false;
        return await _productsRepository.DeleteProduct(productID);
    }

    public async Task<ProductResponse?> GetProductByCondition(Expression<Func<Product, bool>> conditionExpression)
    {
        Product? product = await _productsRepository.GetProductByCondition(conditionExpression);
        if(product == null) return null;
        return _mapper.Map<ProductResponse?>(product);
    }

    public async Task<List<ProductResponse?>> GetProducts()
    {
        var products = await _productsRepository.GetProducts();
        IEnumerable<ProductResponse?> response = _mapper.Map<IEnumerable<ProductResponse>>(products);
        return response.ToList();
    }

    public async Task<List<ProductResponse?>> GetProductsByCondition(Expression<Func<Product, bool>> conditionExpression)
    {
        IEnumerable<Product?> products = await _productsRepository.GetProductsByCondition(conditionExpression);
        //if (product == null) return null;
        IEnumerable<ProductResponse?> productsResponse = _mapper.Map<IEnumerable<ProductResponse?>>(products);
        return productsResponse.ToList();
    }

    public async Task<ProductResponse?> UpdateProduct(ProductUpdateRequest productUpdateRequest)
    {
        var existingProduct = _productsRepository.GetProductByCondition(temp => temp.ProductID == productUpdateRequest.ProductID);
        if (existingProduct == null) throw new ArgumentException("Invalid Product ID.");

        var validationResult = await _productUpdateRequestValidator.ValidateAsync(productUpdateRequest);
        // Check the validation result
        if (!validationResult.IsValid)
        {
            string errors = string.Join(", ", validationResult.Errors.Select(temp => temp.ErrorMessage)); //Error1, Error2, ...
            throw new ArgumentException(errors);
        }

        var product = _mapper.Map<Product>(productUpdateRequest);
        var response = _productsRepository.UpdateProduct(product);
        return _mapper.Map<ProductResponse?>(response);

    }
}