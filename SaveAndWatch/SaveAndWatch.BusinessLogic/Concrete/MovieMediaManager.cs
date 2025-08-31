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
    public class MovieMediaManager : IMovieMediaService
    {
       IMovieMediaDAL MovieMediaDal;
        ILogService logService;
        public MovieMediaManager(IMovieMediaDAL _MovieMediaDAL, ILogService logService)
        {
            MovieMediaDal = _MovieMediaDAL;
            this.logService = logService;
        }
        public EntityResult Add(MovieMedia entity)
        {
            try
            {
                bool result = MovieMediaDal.Add(entity);
                if (result)
                {
                    logService.Add(new Log { LogTypeId = 1, Message = $"Film Medya Eklendi." });
                    return new EntityResult { Data = true, IsSuccess = true, Message = "Film Medya Ekleme İşlemi Başarılı." };
                }
                     
                else
                {
                    logService.Add(new Log { LogTypeId = 6, Message = $"Film Medya Eklenemedi." });
                    return new EntityResult { Data = null, IsSuccess = true, Message = "Film Medya Eklenirken Bir Hata Oluştu." };
                }
                     
            }
            catch(Exception ex)
            {
                logService.Add(new Log { LogTypeId = 4, Message = ex.Message });
                return new EntityResult { IsSuccess = false, ErrorMessage = ex.Message, Message = "Bir Hata Oluştu." };
            }
        }

        public EntityResult Delete(MovieMedia entity)
        {
            try
            {
                bool result = MovieMediaDal.Delete(entity);
                if (result)
                {
                    logService.Add(new Log { LogTypeId = 3, Message = $"Film Medya Silindi." });
                    return new EntityResult { Data = true, IsSuccess = true, Message = "Film Medya Silme İşlemi Başarılı." };
                }
                     
                else
                {
                    logService.Add(new Log { LogTypeId = 7, Message = $"Film Medya Silinemedi." });
                    return new EntityResult { Data = null, IsSuccess = true, Message = "Film Medya Silinirken Bir Hata Oluştu." };
                }
                     
            }
            catch (Exception ex)
            {
                logService.Add(new Log { LogTypeId = 4, Message = ex.Message });
                return new EntityResult { IsSuccess = false, ErrorMessage = ex.Message, Message = "Bir Hata Oluştu." };
            }
        }

        public EntityResult DeleteMedia(int movieId)
        {
            try
            {
                MovieMediaDal.DeleteMedia(movieId);

                logService.Add(new Log { LogTypeId = 3, Message = $"Movie Medya Silindi!" });

                return new EntityResult { Data = true, IsSuccess = true, Message = "Movie Medya Silme İşlemi Başarılı" };

            }
            catch (Exception ex)
            {
                logService.Add(new Log { LogTypeId = 4, Message = ex.Message });

                return new EntityResult { IsSuccess = false, ErrorMessage = ex.Message, Message = "Movie Medya Silme İşlemi Başarısız, Movie Medya Silinirken Bir Hata Oluştu!" };
            }
        }

        public EntityResult GetAll(Expression<Func<MovieMedia,bool>> expression = null,Sortable sortable = Sortable.ASC, params string[] includes)
        {
            try
            {
                List<MovieMedia> result = MovieMediaDal.GetAll(expression, sortable, includes).ToList();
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
                MovieMedia result = MovieMediaDal.GetById(id);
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

        public EntityResult Update(MovieMedia entity)
        {
            try
            {
                bool result = MovieMediaDal.Update(entity);
                if (result)
                {
                    logService.Add(new Log { LogTypeId = 2, Message = $"Film Medya Güncellendi." });
                    return new EntityResult { Data = true, IsSuccess = true, Message = "Film Medya Güncelleme İşlemi Başarılı." };
                }
                     
                else
                {
                    logService.Add(new Log { LogTypeId = 6, Message = $"Film Medya Güncellenemedi." });
                    return new EntityResult { Data = null, IsSuccess = true, Message = "Film Medya Güncellenirken Bir Hata Oluştu." };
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
