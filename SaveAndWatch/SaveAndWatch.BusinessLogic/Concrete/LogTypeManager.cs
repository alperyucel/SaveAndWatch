using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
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
    public class LogTypeManager : ILogTypeService
    {
        ILogTypeDAL logTypeDal;
        ILogService logService;
        public LogTypeManager(ILogTypeDAL logTypeDAL, ILogService logService)
        {
            this.logTypeDal = logTypeDAL;
            this.logService = logService;
        }
        public EntityResult Add(LogType entity)
        {
            try
            {
                bool result = logTypeDal.Add(entity);
                if (result)
                {
                    logService.Add(new Log { LogTypeId = 1, Message = $"{entity.LogTypeName} isimli log türü eklendi." });
                    return new EntityResult { Data = true, IsSuccess = true, Message = "Log Türü Eklendi" };
                }
                else
                {
                    logService.Add(new Log { LogTypeId = 6, Message = $"{entity.LogTypeName} isimli log türü eklenemedi." });
                    return new EntityResult { Data = true, IsSuccess = true, Message = "Log Türü Eklenemedi" };
                }
            }
            catch(Exception e)
            {
                logService.Add(new Log { LogTypeId = 4, Message = e.Message });
                return new EntityResult { Data = true, IsSuccess = true, Message = "Hata Oluştu, Log Türü Eklenemedi." };
            }
        }

        public EntityResult Delete(LogType entity)
        {
            try
            {
                bool result = logTypeDal.Delete(entity);
                if (result)
                {
                    logService.Add(new Log { LogTypeId = 3, Message = $"{entity.LogTypeName} isimli log türü silindi." });
                    return new EntityResult { Data = true, IsSuccess = true, Message = "Log Türü Silindi" };
                }
                else
                {
                    logService.Add(new Log { LogTypeId = 7, Message = $"{entity.LogTypeName} isimli log türü silinemedi." });
                    return new EntityResult { Data = true, IsSuccess = true, Message = "Log Türü Silinemedi" };
                }
            }
            catch (Exception e)
            {
                logService.Add(new Log { LogTypeId = 4, Message = e.Message });
                return new EntityResult { Data = true, IsSuccess = true, Message = "Hata Oluştu, Log Türü Silinemedi." };
            }
        }

        public EntityResult GetAll(Expression<Func<LogType, bool>> expression = null, Sortable sortable = Sortable.ASC, params string[] includes)
        {
            try
            {
                List<LogType> data = logTypeDal.GetAll(expression, sortable, includes).ToList();
                if (data != null && data.Count > 0)
                {
                     
                    return new EntityResult { Data = data, IsSuccess = true };
                }
                else
                {
                     
                    return new EntityResult { IsSuccess = true, Message = "Veri Bulunamadı." };
                }
            }
            catch (Exception e)
            {
                logService.Add(new Log { LogTypeId = 4, Message = e.Message });
                return new EntityResult { Data = true, IsSuccess = true, Message = " Veri Çekilirken Hata Oluştu." };
            }
        }

        public EntityResult GetById(int id)
        {
            try
            {
                LogType data = logTypeDal.GetById(id);
                if (data != null )
                {

                    return new EntityResult { Data = data, IsSuccess = true };
                }
                else
                {
                     
                    return new EntityResult { IsSuccess = false, Message = "Veri Bulunamadı." };
                }
            }
            catch (Exception e)
            {
                logService.Add(new Log { LogTypeId = 4, Message = e.Message });
                return new EntityResult { Data = true, IsSuccess = true, Message = " Veri Çekilirken Hata Oluştu." };
            }
        }

        public EntityResult Update(LogType entity)
        {
            try
            {
                bool result = logTypeDal.Update(entity);
                if (result != null)
                {
                    logService.Add(new Log { LogTypeId = 2, Message = $"{entity.LogTypeName} isimli log türü güncellendi." });
                    return new EntityResult { Data = true, IsSuccess = true };
                }
                else
                {
                    logService.Add(new Log { LogTypeId = 6, Message = $"{entity.LogTypeName} isimli log türü güncellenemedi." });
                    return new EntityResult { IsSuccess = false, Message = "Veri Validasyona Uygun Değil!." };
                }
            }
            catch (Exception e)
            {
                logService.Add(new Log { LogTypeId = 4, Message = e.Message });
                return new EntityResult { Data = true, IsSuccess = true, Message = " Veri Güncellenirken Hata Oluştu." };
            }
        }
    }
}
