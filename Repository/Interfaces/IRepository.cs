using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LocadoraMVC.Models;

namespace LocadoraMVC.Repository.Interfaces
{
    public interface IRepository<T>
    {
        public Task<List<T>> BuscarTodosAsync();
        Task AddEntidadeAsync(T obj);
        Task<T> GetByIdAsync(int id);
        Task<string> DeleteAsync(int id);
    }
}