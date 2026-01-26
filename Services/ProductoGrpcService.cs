using Grpc.Core;
using GraphQLPoligran.Protos;
using GraphQLPoligran.Repositories;
using GraphQLPoligran.Models;

namespace GraphQLPoligran.Services
{
    public class ProductoGrpcService : ProductoService.ProductoServiceBase
    {
        private readonly IProductoRepository _repository;
        private readonly ILogger<ProductoGrpcService> _logger;

        public ProductoGrpcService(IProductoRepository repository, ILogger<ProductoGrpcService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public override async Task<ProductoList> GetProductos(EmptyP request, ServerCallContext context)
        {
            try
            {
                var productos = await _repository.GetAll();
                var response = new ProductoList();
                response.Productos.AddRange(productos.Select(p => new ProductoResponse
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    Precio = (double)p.Precio
                }));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en GetProductos gRPC");
                throw new RpcException(new Status(StatusCode.Internal, ex.Message));
            }
        }

        public override async Task<ProductoResponse> GetProductoById(IdRequest request, ServerCallContext context)
        {
            try
            {
                var p = await _repository.GetById(request.Id);
                if (p == null) throw new RpcException(new Status(StatusCode.NotFound, $"Producto {request.Id} no encontrado"));

                return new ProductoResponse
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    Precio = (double)p.Precio
                };
            }
            catch (RpcException) { throw; }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en GetProductoById gRPC");
                throw new RpcException(new Status(StatusCode.Internal, ex.Message));
            }
        }

        public override async Task<ProductoResponse> AddProducto(CreateProductoRequest request, ServerCallContext context)
        {
            try
            {
                var p = new Producto
                {
                    Nombre = request.Nombre,
                    Descripcion = request.Descripcion,
                    Precio = (decimal)request.Precio
                };
                var created = await _repository.Add(p);
                return new ProductoResponse
                {
                    Id = created.Id,
                    Nombre = created.Nombre,
                    Descripcion = created.Descripcion,
                    Precio = (double)created.Precio
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en AddProducto gRPC");
                throw new RpcException(new Status(StatusCode.Internal, ex.Message));
            }
        }

        public override async Task<ProductoResponse> UpdateProducto(UpdateProductoRequest request, ServerCallContext context)
        {
            try
            {
                var p = new Producto
                {
                    Id = request.Id,
                    Nombre = request.Nombre,
                    Descripcion = request.Descripcion,
                    Precio = (decimal)request.Precio
                };
                var updated = await _repository.Update(p);
                if (updated == null) throw new RpcException(new Status(StatusCode.NotFound, $"Producto {request.Id} no encontrado"));

                return new ProductoResponse
                {
                    Id = updated.Id,
                    Nombre = updated.Nombre,
                    Descripcion = updated.Descripcion,
                    Precio = (double)updated.Precio
                };
            }
            catch (RpcException) { throw; }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en UpdateProducto gRPC");
                throw new RpcException(new Status(StatusCode.Internal, ex.Message));
            }
        }

        public override async Task<DeleteResponse> DeleteProducto(IdRequest request, ServerCallContext context)
        {
            try
            {
                var success = await _repository.Delete(request.Id);
                return new DeleteResponse { Success = success };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en DeleteProducto gRPC");
                throw new RpcException(new Status(StatusCode.Internal, ex.Message));
            }
        }
    }
}
