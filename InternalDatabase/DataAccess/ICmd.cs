using InternalDatabase.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace InternalDatabase.DataAccess
{
    public interface ICmd<T> where T : Base
    {
        int PageSize { get; set; }
        Task Add(T entity);
        Task Add(List<T> entities);
        Task Update(T entity);
        Task Update(List<T> entities);
        Task Delete(T entity);
        Task Delete(List<T> entity);
        Task DeletePhysical(T entity);

        Task DeletePhysical(List<T> entities);
        //Task Delete(List<T> entities);

        Task<IEnumerable<T>> GetAll();
        Task<IEnumerable<T>> GetAllWithoutFilter();
        Task<IEnumerable<T>> GetAll(int PageNumber);

        Task<T> GetFirst(Expression<Func<T, bool>> expression);
        Task<T> GetFirstWithoutFilter(Expression<Func<T, bool>> expression);
        Task<T> GetFirst();
        Task<T> GetFirst(Expression<Func<T, bool>> expression, params string[] includes);
        Task<T> GetFirstAsNoTracking(Expression<Func<T, bool>> expression, params string[] includes);
        Task<T> GetFirst(Expression<Func<T, bool>> expression, params Expression<Func<T, object>>[] includes);
        Task<T> GetLast();
        Task<T> GetLast(params string[] includes);
        Task<T> GetLast(Expression<Func<T, bool>> expression, params string[] includes);
        Task<T> GetLast(Expression<Func<T, bool>> expression);
        DbSet<T> Table { get; set; }
        int PageCount { get; set; }
        Task<IEnumerable<T>> GetBy(Expression<Func<T, bool>> expression);
        Task<IEnumerable<T>> GetBy(Expression<Func<T, bool>> expression, int PageNumber);
        Task<IEnumerable<T>> GetBy(Expression<Func<T, bool>> filter = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, params Expression<Func<T, object>>[] includes);

        Task<IEnumerable<TType>> GetBy<TType>(Expression<Func<T, bool>> where, Expression<Func<T, TType>> selectn, params Expression<Func<T, object>>[] includes);
        Task<IEnumerable<T>> GetBy<TType>(Expression<Func<T, bool>> where, params Expression<Func<T, object>>[] includes);
        Task<IEnumerable<T>> GetBy(Expression<Func<T, bool>> where, params string[] includes);

        Task<IEnumerable<TType>> GetBy<TType>(Expression<Func<T, bool>> where, Expression<Func<T, TType>> selectn, int Skip, int Take, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy, params Expression<Func<T, object>>[] includes);
      

    }
}
