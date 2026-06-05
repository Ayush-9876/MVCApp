using Microsoft.EntityFrameworkCore;
using MVCApp.Data;
using MVCApp.Models;
using MVCApp.Repository;

namespace MVCApp.Models
{
    public class productimplement : Iproductinterface
    {
        
        private readonly sqlcontext _context;
        public productimplement(sqlcontext context)
        {
            _context = context;
        }
        public async Task<Produtclass> creteproduct(Produtclass produtclass)
        {
            var produtvalue =  await _context.productclasses.FirstOrDefaultAsync(p => p.prouctcode == produtclass.prouctcode);
            if(produtvalue == null)
            {
                _context.productclasses.Add(produtclass);
                await _context.SaveChangesAsync();
                return produtclass;
            }
            produtvalue.prouctcode = produtclass.prouctcode;
            produtvalue.unitprice = produtclass.unitprice;
            produtvalue.stock = produtclass.stock;
            produtvalue.Name = produtclass.Name;
            await _context.SaveChangesAsync();
            return produtvalue;
        }

        public async Task<bool> deleteproduct(int Id)
        {
            var produtvalue = await _context.productclasses.FirstOrDefaultAsync(p => p.Id == Id);
            if (produtvalue != null)
            {
                _context.productclasses.Remove(produtvalue);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<Produtclass> updateproduct(Produtclass produtclass)
        {
            var produtvalue = await _context.productclasses.FirstOrDefaultAsync(p => p.Id == produtclass.Id);
            if (produtvalue != null)
            {
                produtvalue.prouctcode = produtclass.prouctcode;
                produtvalue.unitprice = produtclass.unitprice;
                produtvalue.stock = produtclass.stock;
                produtvalue.Name = produtclass.Name;
                await _context.SaveChangesAsync();
                return produtvalue;
            }
            return null;
        }

        public async Task<List<Produtclass>> getallproduct()
        {
            return await _context.productclasses.ToListAsync();
        }

        public async Task<Produtclass> getproductbyid(int Id)
        {
            var produtvalue = await _context.productclasses.FirstOrDefaultAsync(p => p.Id == Id);
            if (produtvalue != null)
            {
                return produtvalue;
            }
            return null;
        }
    }
}
