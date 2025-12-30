using System.Linq.Expressions;
using AutoMapper;
using eCommerce.BusinessLogicLayer.DTO;
using eCommerce.BusinessLogicLayer.RabbitMQ;
using eCommerce.BusinessLogicLayer.ServiceContracts;
using eCommerce.DataAccessLayer.Entities;
using eCommerce.DataAccessLayer.RepositoryContracts;
using FluentValidation;
using FluentValidation.Results;

namespace eCommerce.BusinessLogicLayer.Services;

public class ProductsService:IProductService
{
    private readonly IValidator<ProductAddRequest> _productAddRequestValidator;
    private readonly IValidator<ProductUpdateRequest> _productUpdateRequestValidator;
    private readonly IMapper _mapper;
    private readonly IProductsRepository  _productsRepository;
    private readonly IRabbitMQPublisher  _rabbitMQPublisher;

    public ProductsService(IValidator<ProductAddRequest> productAddRequestValidator,
        IValidator<ProductUpdateRequest> productUpdateRequestValidator,
        IMapper mapper,
        IProductsRepository productsRepository,IRabbitMQPublisher  rabbitMQPublisher)
    {
        _productAddRequestValidator = productAddRequestValidator;
        _productUpdateRequestValidator = productUpdateRequestValidator;
        _mapper = mapper;
        _productsRepository = productsRepository;
        _rabbitMQPublisher = rabbitMQPublisher;
    }
    public async Task<List<ProductResponse?>> GetProducts()
    {
        IEnumerable<Product> products= await _productsRepository.GetProducts();
        IEnumerable<ProductResponse?> productResponse= _mapper.Map<IEnumerable<ProductResponse?>>(products);
        return productResponse.ToList();
    }

    public async Task<List<ProductResponse?>> GetProductsByCondition(Expression<Func<Product, bool>> conditionExpression)
    {
        IEnumerable<Product?> products = await _productsRepository.GetProductsByCondition(conditionExpression);
        return _mapper.Map<List<ProductResponse?>>(products).ToList();
    }

    public async Task<ProductResponse?> GetProductByCondition(Expression<Func<Product, bool>> conditionExpression)
    {
        Product? product = await _productsRepository.GetProductByCondition(conditionExpression);
        if (product == null)
        {
            return null;
        }
        return _mapper.Map<ProductResponse?>(product);
    }

    public async Task<ProductResponse?> AddProduct(ProductAddRequest productAddRequest)
    {
        if (productAddRequest == null)
        {
            throw new ArgumentNullException(nameof(productAddRequest));
        }
        //validate product using fluent validations
        ValidationResult validationResult = await _productAddRequestValidator.ValidateAsync(productAddRequest);
            
        //check validation status
        if (!validationResult.IsValid)
        {
            string errors=string.Join(", ",validationResult.Errors.Select(temp => temp.ErrorMessage));
            throw new ArgumentException(errors);
        }

        Product product= _mapper.Map<Product>(productAddRequest);
        Product? addedProduct =await _productsRepository.AddProduct(product);
        if (addedProduct == null)
        {
            return null;
        }
        ProductResponse addedProductResponse= _mapper.Map<ProductResponse>(addedProduct);
        return addedProductResponse;
    }

    public async Task<ProductResponse?> UpdateProduct(ProductUpdateRequest productUpdateRequest)
    {
        if (productUpdateRequest == null)
        {
            throw new ArgumentNullException(nameof(productUpdateRequest));
        }

        ValidationResult validationResult = await _productUpdateRequestValidator.ValidateAsync(productUpdateRequest);
        if (!validationResult.IsValid)
        {
            string errors=string.Join(", ",validationResult.Errors.Select(temp => temp.ErrorMessage));
            throw new ArgumentException(errors);
        }
        Product? existingProduct = await _productsRepository.GetProductByCondition(temp=>temp.ProductId==productUpdateRequest.ProductId);
        if (existingProduct == null)
        {
            throw new ArgumentException("Invalid product id");
        }
        Product product = _mapper.Map<Product>(productUpdateRequest);
            string routingKey = "product.update.name";
            //var message = new ProductNameUpdateMessage(product.ProductId,product.ProductName );
            //_rabbitMQPublisher.Publish<ProductNameUpdateMessage>(routingKey,message);
            _rabbitMQPublisher.Publish<Product>(routingKey,product);
        
        Product? updatedProduct=await _productsRepository.UpdateProduct(product);
        if (updatedProduct == null)
        {
            return null;
        }
        ProductResponse updatedProductResponse= _mapper.Map<ProductResponse>(updatedProduct);
        return updatedProductResponse;
    }

    public async Task<bool> DeleteProduct(Guid productID)
    {
        if (productID == Guid.Empty)
        {
            throw new ArgumentNullException(nameof(productID));
        }
        Product existingProduct=await _productsRepository.GetProductByCondition(temp=>temp.ProductId==productID);
        if (existingProduct == null)
        {
            return false;
        }
        bool isDeleted=await _productsRepository.DeleteProduct(existingProduct.ProductId);
        if (isDeleted)
        {
            string routingKey = "product.delete";
            var message=new ProductDeleteMessage(existingProduct.ProductId,existingProduct.ProductName,existingProduct.UnitPrice);
            _rabbitMQPublisher.Publish(routingKey,message);
        }
        return isDeleted;
    }
}