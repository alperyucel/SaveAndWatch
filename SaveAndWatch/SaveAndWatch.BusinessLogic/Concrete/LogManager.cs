using SaveAndWatch.BusinessLogic.Abstract;
using SaveAndWatch.Core.BusinessLogic;
using SaveAndWatch.Core.DataAccess;
using SaveAndWatch.DataAccess.Abstract;
using SaveAndWatch.Entity.POCO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SaveAndWatch.BusinessLogic.Concrete
{
    public class LogManager : ILogService
    {
        ILogDAL logDal;
        public LogManager(ILogDAL logDAL)
        {
            this.logDal = logDAL;
        }
        public EntityResult Add(Log entity)
        {
            try
            {
                bool result = logDal.Add(entity);
                if (result)
                    return new EntityResult { Data = result, IsSuccess = result };
                else
                    return new EntityResult { Data = result, IsSuccess = result };

            }
            catch (Exception ex)
            {
                return new EntityResult { Data = false, IsSuccess = false, ErrorMessage = ex.Message };


            }
        }

        public EntityResult Delete(Log entity)
        {
            try
            {
                bool result = logDal.Delete(entity);
                if (result)
                    return new EntityResult { Data = result, IsSuccess = result };
                else
                    return new EntityResult { Data = result, IsSuccess = result };

            }
            catch (Exception ex)
            {
                return new EntityResult { Data = false, IsSuccess = false, ErrorMessage = ex.Message };


            }
        }

        public EntityResult GetAll(Expression<Func<Log, bool>> expression = null, Sortable sortable = Sortable.ASC, params string[] includes)
        {
            try
            {
                List<Log> result = logDal.GetAll(expression, sortable, includes).ToList();
                if (result != null)
                    return new EntityResult { Data = result, IsSuccess = true };
                else
                    return new EntityResult { IsSuccess = false };

            }
            catch (Exception ex)
            {
                return new EntityResult { IsSuccess = false, ErrorMessage = ex.Message };


            }
        }

        public EntityResult GetById(int id)
        {
            try
            {
                Log result = logDal.GetById(id);
                if (result != null)
                    return new EntityResult { Data = result, IsSuccess = true };
                else
                    return new EntityResult { IsSuccess = false };

            }
            catch (Exception ex)
            {
                return new EntityResult { IsSuccess = false, ErrorMessage = ex.Message };
            }
        }

        public EntityResult Update(Log entity)
        {
            try
            {
                bool result = logDal.Update(entity);
                if (result)
                    return new EntityResult { Data = result, IsSuccess = result };
                else
                    return new EntityResult { Data = result, IsSuccess = result };

            }
            catch (Exception ex)
            {
                return new EntityResult { Data = false, IsSuccess = false, ErrorMessage = ex.Message };


            }
        }
    }
}
