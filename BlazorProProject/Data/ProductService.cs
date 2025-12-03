using System.Threading.Tasks;
public class ProductService{
public Task<List<Product>> GetProductsAsync(){
return Task.FromResult(new List<Product>{
new Product{Name="Laptop",Description="High speed performance",Price=60000},
new Product{Name="Headphones",Description="Noise cancelling",Price=3000},
new Product{Name="Keyboard",Description="Mechanical RGB keyboard",Price=2500}
});
}}