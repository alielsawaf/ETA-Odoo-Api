using InternalDatabase.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IdentityModel.Metadata;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace InternalDatabase.DataAccess
{
    public class Cmd<T> : ICmd<T> where T : Base
    {
        public static int _PageSize = 100;
        public int PageSize { get => _PageSize; set => _PageSize = value; }
        public DbSet<T> Table { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public ApplicationDBContext db { get; }
        private DbSet<T> Entity { get; set; }


        public Cmd(ApplicationDBContext db)
        {

            this.db = db;
            Entity = db.Set<T>();
        }

        private Expression<Func<T, bool>> CheckActive()
        {
            if (Info.Setting == null)
                return x => x.RowStatus == RowStatus.Active;
            else
            {

                return x => x.RowStatus == RowStatus.Active && x.RegistrationTaxFlag == Info.RegistrationTaxFlag;
            }
        }
        public async Task Add(T entity)
        {
            await db.Set<T>().AddAsync(entity);
            await db.SaveChangesAsync();
        }

        public async Task Add(List<T> entity)
        {
            await db.Set<T>().AddRangeAsync(entity);
            await db.SaveChangesAsync();
        }

        public async Task Update(T entity)
        {
            db.Entry<T>(entity).State = EntityState.Modified;
            await db.SaveChangesAsync();
        }

        public async Task Update(List<T> entity)
        {
            var d = await db.Set<T>().ToListAsync();
            d.Where(x => entity.Contains(x)).ToList().ForEach(x =>
            {
                x = entity.First(dd => dd == x);
            });
            await db.SaveChangesAsync();
        }

        public async Task Delete(T entity)
        {
            //var entit = entity as Base;
            entity.RowStatus = RowStatus.Delete;
            db.Set<T>().Update(entity);
            await db.SaveChangesAsync();
        }
        public async Task Delete(List<T> entity)
        {
            //var entit = entity as Base;
            foreach (var item in entity)
            {

                item.RowStatus = RowStatus.Delete;

            }
            await Update(entity);
        }



        public async Task<IEnumerable<T>> GetAll()
        {
            if (typeof(Base).IsAssignableFrom(typeof(T)))
                return await db.Set<T>().Where(CheckActive()).ToListAsync();
            else
                return await db.Set<T>().ToListAsync();
        }
        public async Task<IEnumerable<T>> GetAll(int PageNumber)
        {
            return await db.Set<T>().Where(CheckActive()).Skip(PageSize * (PageNumber - 1)).Take(PageSize).ToListAsync();
        }
        public async Task<IEnumerable<T>> GetAllWithoutFilter()
        {
            return await db.Set<T>().ToListAsync();
        }

        public async Task<IEnumerable<T>> GetBy(Expression<Func<T, bool>> expression)
        {

            return await db.Set<T>().Where(CheckActive()).Where(expression).ToListAsync();
        }



        public int PageCount { get; set; }



        public async Task<T> GetFirst(Expression<Func<T, bool>> expression)
        {
            return await db.Set<T>().Where(CheckActive()).FirstOrDefaultAsync(expression);
        }

        public async Task<T> GetFirst()
        {
            return await Entity.Where(CheckActive()).FirstOrDefaultAsync();
        }
        public async Task<T> GetFirstWithoutFilter(Expression<Func<T, bool>> expression)
        {

            return await db.Set<T>().FirstOrDefaultAsync(expression);
        }

        public async Task<T> GetFirst(Expression<Func<T, bool>> expression, params string[] includes)
        {
            IQueryable<T> query = db.Set<T>();
            query = query.Where(CheckActive());
            if (expression != null)
            {
                query = query.Where(expression);
            }
            foreach (var item in includes)
            {
                query = query.Include(item);

            }

            return await query.FirstOrDefaultAsync();
        }
        public async Task<T> GetFirstAsNoTracking(Expression<Func<T, bool>> expression, params string[] includes)
        {
            IQueryable<T> query = db.Set<T>();
            query = query.Where(CheckActive());
            if (expression != null)
            {
                query = query.Where(expression);
            }
            foreach (var item in includes)
            {
                query = query.Include(item);

            }

            return await query.AsNoTracking().FirstOrDefaultAsync();
        }
        public async Task<T> GetLast(Expression<Func<T, bool>> expression, params string[] includes)
        {
            IQueryable<T> query = db.Set<T>();
            query = query.Where(CheckActive()).OrderByDescending(x => x.Id);
            if (expression != null)
            {
                query = query.Where(expression);
            }
            foreach (var item in includes)
            {
                query = query.Include(item);

            }

            return await query.FirstOrDefaultAsync();
        }
        public async Task<T> GetLast(Expression<Func<T, bool>> expression)
        {
            IQueryable<T> query = db.Set<T>();
            query = query.Where(CheckActive()).OrderByDescending(x => x.Id);
            if (expression != null)
            {
                query = query.Where(expression);
            }


            return await query.FirstOrDefaultAsync();
        }
        public async Task<T> GetLast()
        {
            IQueryable<T> query = db.Set<T>();
            query = query.Where(CheckActive()).OrderByDescending(x => x.Id);


            return await query.FirstOrDefaultAsync();
        }
        public async Task<T> GetLast(params string[] includes)
        {
            IQueryable<T> query = db.Set<T>();
            query = query.Where(CheckActive()).OrderByDescending(x => x.Id);

            foreach (var item in includes)
            {
                query = query.Include(item);

            }

            return await query.FirstOrDefaultAsync();
        }
        public async Task<T> GetFirst(Expression<Func<T, bool>> expression, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = db.Set<T>();
            query = query.Where(CheckActive());
            if (expression != null)
            {
                query = query.Where(expression);
            }
            foreach (var item in includes)
            {
                query = query.Include(item);

            }

            return await query.FirstOrDefaultAsync();
        }

        public virtual async Task<IEnumerable<T>> GetBy(Expression<Func<T, bool>> filter = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, params Expression<Func<T, object>>[] includes)

        {
            IQueryable<T> query = db.Set<T>();
            query = query.Where(CheckActive());

            if (filter != null)
            {
                query = query.Where(filter);
            }

            foreach (var item in includes)
            {
                query = query.Include(item);

            }

            if (orderBy != null)
            {
                return await orderBy(query).ToListAsync();
            }
            else
            {
                return await query.ToListAsync();
            }
        }

        public async Task<IEnumerable<T>> GetBy(Expression<Func<T, bool>> expression, int PageNumber)
        {
            var count = await db.Set<T>().Where(CheckActive()).Where(expression).CountAsync();
            PageCount = Convert.ToInt32(Math.Ceiling((decimal)count / PageSize));
            return await Entity.Where(CheckActive()).Where(expression).Skip(PageSize * (PageNumber - 1)).Take(PageSize).ToListAsync();

        }
        public async Task<IEnumerable<T>> GetBy<TType>(Expression<Func<T, bool>> where, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = db.Set<T>();
            query = query.Where(CheckActive());
            if (where != null)
            {
                query = query.Where(where);
            }
            foreach (var item in includes)
            {
                query = query.Include(item);

            }

            return await query.ToListAsync();
        }
        public async Task<IEnumerable<T>> GetBy(Expression<Func<T, bool>> where, params string[] includes)
        {
            IQueryable<T> query = db.Set<T>();
            query = query.Where(CheckActive());
            if (where != null)
            {
                query = query.Where(where);
            }
            foreach (var item in includes)
            {
                query = query.Include(item);

            }

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<TType>> GetBy<TType>(Expression<Func<T, bool>> where, Expression<Func<T, TType>> selectn, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = db.Set<T>();
            query = query.Where(CheckActive());
            if (where != null)
            {
                query = query.Where(where);
            }
            foreach (var item in includes)
            {
                query = query.Include(item);

            }

            return await query.Select(selectn).ToListAsync();
        }
        public async Task<IEnumerable<TType>> GetBy<TType>(Expression<Func<T, bool>> where, Expression<Func<T, TType>> selectn, int Skip, int Take, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = db.Set<T>();
            query = query.Where(CheckActive());
            if (where != null)
            {
                query = query.Where(where);
            }

            foreach (var item in includes)
            {
                query = query.Include(item);

            }
            if (orderBy != null)
            {
                return await orderBy(query).Skip(Take * (Skip - 1)).Take(Take).Select(selectn).ToListAsync();
            }
            //query = query.Skip(Take *Skip-1).Take(Take);
            return await query.Select(selectn).ToListAsync();
        }

        public async Task DeletePhysical(T entity)
        {
            db.Set<T>().Remove(entity);
            await db.SaveChangesAsync();
        }

        public async Task DeletePhysical(List<T> entities)
        {
            db.Set<T>().RemoveRange(entities);
            await db.SaveChangesAsync();
        }


    }
}
