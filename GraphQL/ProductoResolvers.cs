using GraphQLPoligran.Models;
using GraphQLPoligran.Repositories;

namespace GraphQLPoligran.GraphQL
{
    public class Query
    {
        public async Task<IEnumerable<Producto>> GetProductos([Service] IProductoRepository repository)
        {
            try
            {
                return await repository.GetAll();
            }
            catch (Exception ex)
            {
                throw new GraphQLException(ErrorBuilder.New()
                    .SetMessage("Error al obtener los productos: " + ex.Message)
                    .Build());
            }
        }

        public async Task<Producto?> GetProductoById([Service] IProductoRepository repository, int id)
        {
            try
            {
                var producto = await repository.GetById(id);
                if (producto == null)
                {
                    throw new GraphQLException(ErrorBuilder.New()
                        .SetMessage($"Producto con ID {id} no encontrado.")
                        .Build());
                }
                return producto;
            }
            catch (GraphQLException) { throw; }
            catch (Exception ex)
            {
                throw new GraphQLException(ErrorBuilder.New()
                    .SetMessage("Error al buscar el producto: " + ex.Message)
                    .Build());
            }
        }
    }

    public class Mutation
    {
        public async Task<Producto> AddProducto([Service] IProductoRepository repository, string nombre, string descripcion, decimal precio)
        {
            try
            {
                var producto = new Producto { Nombre = nombre, Descripcion = descripcion, Precio = precio };
                return await repository.Add(producto);
            }
            catch (Exception ex)
            {
                throw new GraphQLException(ErrorBuilder.New()
                    .SetMessage("Error al agregar el producto: " + ex.Message)
                    .Build());
            }
        }

        public async Task<Producto?> UpdateProducto([Service] IProductoRepository repository, int id, string nombre, string descripcion, decimal precio)
        {
            try
            {
                var producto = new Producto { Id = id, Nombre = nombre, Descripcion = descripcion, Precio = precio };
                var result = await repository.Update(producto);
                if (result == null)
                {
                    throw new GraphQLException(ErrorBuilder.New()
                        .SetMessage($"Producto con ID {id} no encontrado para actualizar.")
                        .Build());
                }
                return result;
            }
            catch (GraphQLException) { throw; }
            catch (Exception ex)
            {
                throw new GraphQLException(ErrorBuilder.New()
                    .SetMessage("Error al actualizar el producto: " + ex.Message)
                    .Build());
            }
        }

        public async Task<bool> DeleteProducto([Service] IProductoRepository repository, int id)
        {
            try
            {
                var success = await repository.Delete(id);
                if (!success)
                {
                    throw new GraphQLException(ErrorBuilder.New()
                        .SetMessage($"Producto con ID {id} no encontrado para eliminar.")
                        .Build());
                }
                return true;
            }
            catch (GraphQLException) { throw; }
            catch (Exception ex)
            {
                throw new GraphQLException(ErrorBuilder.New()
                    .SetMessage("Error al eliminar el producto: " + ex.Message)
                    .Build());
            }
        }
    }
}
