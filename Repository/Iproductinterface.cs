using MVCApp.Models;

namespace MVCApp.Repository
{
    public interface Iproductinterface
    {
        Task<Produtclass> creteproduct(Produtclass produtclass);
        Task<bool> deleteproduct(int Id);
        Task<Produtclass> updateproduct(Produtclass produtclass);
        Task<List<Produtclass>> getallproduct();
        Task<Produtclass> getproductbyid(int Id);
    }
}
