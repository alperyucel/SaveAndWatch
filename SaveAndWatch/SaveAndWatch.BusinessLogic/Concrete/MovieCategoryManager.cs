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
    public class MovieCategoryManager : IMovieCategoryService
    {
        IMovieCategoryDAL MovieCategoryDal;
        ILogService logService;
        public MovieCategoryManager(IMovieCategoryDAL _MovieCategoryDAL, ILogService logService)
        {
            MovieCategoryDal = _MovieCategoryDAL;
            this.logService = logService;
        }
        public EntityResult Add(MovieCategory entity)
        {
            try
            {
                bool result = MovieCategoryDal.Add(entity);
                if (result)
                {
                    logService.Add(new Log { LogTypeId = 1, Message = $"Film Kategorisi Eklendi." });
                    return new EntityResult { Data = true, IsSuccess = true, Message = "Film Kategorisi Ekleme İşlemi Başarılı." };
                }
                     
                else
                {
                    logService.Add(new Log { LogTypeId = 6, Message = $"Film Kategorisi Eklenemedi." });
                    return new EntityResult { Data = null, IsSuccess = true, Message = "Film Kategorisi Eklenirken Bir Hata Oluştu." };
                }
                     
            }
            catch(Exception ex)
            {
                logService.Add(new Log { LogTypeId = 4, Message = ex.Message });
                return new EntityResult { IsSuccess = false, ErrorMessage = ex.Message, Message = "Bir Hata Oluştu." };
            }
        }

        public EntityResult Delete(MovieCategory entity)
        {
            try
            {
                bool result = MovieCategoryDal.Delete(entity);
                if (result)
                {
                    logService.Add(new Log { LogTypeId = 3, Message = $"Film Kategorisi Silindi." });
                    return new EntityResult { Data = true, IsSuccess = true, Message = "Fim Kategorisi Silme İşlemi Başarılı." };
                }
                     
                else
                {
                    logService.Add(new Log { LogTypeId = 7, Message = $"Film Kategorisi Eklenemedi." });
                    return new EntityResult { Data = null, IsSuccess = true, Message = "Film Kategorisi Silinirken Bir Hata Oluştu." };
                }
                     
            }
            catch (Exception ex)
            {
                logService.Add(new Log { LogTypeId = 4, Message = ex.Message });
                return new EntityResult { IsSuccess = false, ErrorMessage = ex.Message, Message = "Bir Hata Oluştu." };
            }
        }

        public EntityResult DeleteMovie(int movieId)
        {
            try
            {
                MovieCategoryDal.DeleteMovie(movieId);

                logService.Add(new Log { LogTypeId = 3, Message = $"Movie Başarıyla Silindi!" });

                return new EntityResult { Data = true, IsSuccess = true, Message = "Movie Silme İşlemi Başarılı" };

            }
            catch (Exception ex)
            {
                logService.Add(new Log { LogTypeId = 4, Message = ex.Message });

                return new EntityResult { IsSuccess = false, ErrorMessage = ex.Message, Message = "Movie Silme İşlemi Başarısız, Movie Silinirken Bir Hata Oluştu!" };
            }
        }

        public EntityResult GetAll(Expression<Func<MovieCategory,bool>> expression = null,Sortable sortable = Sortable.ASC, params string[] includes)
        {
            try
            {
                List<MovieCategory> result = MovieCategoryDal.GetAll(expression, sortable, includes).ToList();
                if (result != null)
                    return new EntityResult { Data = result, IsSuccess = true };
                else
                    return new EntityResult { IsSuccess = false };
            }
            catch (Exception ex)
            {
                logService.Add(new Log { LogTypeId = 4, Message = ex.Message });
                return new EntityResult { IsSuccess = false, ErrorMessage = ex.Message, Message = "Bir Hata Oluştu." };
            }
        }

        public EntityResult GetById(int id)
        {
            try
            {
                MovieCategory result = MovieCategoryDal.GetById(id);
                if (result != null)
                    return new EntityResult { Data = result, IsSuccess = true };
                else
                    return new EntityResult { IsSuccess = false };
            }
            catch (Exception ex)
            {
                logService.Add(new Log { LogTypeId = 4, Message = ex.Message });
                return new EntityResult { IsSuccess = false, ErrorMessage = ex.Message, Message = "Bir Hata Oluştu." };
            }
        }

        public EntityResult Update(MovieCategory entity)
        {
            try
            {
                bool result = MovieCategoryDal.Update(entity);
                if (result)
                {
                    logService.Add(new Log { LogTypeId = 2, Message = $"Film Kategorisi Güncellendi." });
                    return new EntityResult { Data = true, IsSuccess = true, Message = "Film Kategorisi Güncelleme İşlemi Başarılı." };
                }
                     
                else
                {
                    logService.Add(new Log { LogTypeId = 6, Message = $"Film Kategorisi Güncellenemedi." });
                    return new EntityResult { Data = null, IsSuccess = true, Message = "Film Kategorisi Güncellenirken Bir Hata Oluştu." };
                }
                     
            }
            catch (Exception ex)
            {
                logService.Add(new Log { LogTypeId = 4, Message = ex.Message });
                return new EntityResult { IsSuccess = false, ErrorMessage = ex.Message, Message = "Güncelleme İşlemi Sırasında Bir Hata Oluştu." };
            }
        }
    }
}
