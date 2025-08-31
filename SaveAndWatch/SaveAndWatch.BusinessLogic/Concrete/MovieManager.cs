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
    public class MovieManager : IMovieService
    {
        IMovieDAL movieDal;
        ILogService logService;
        public MovieManager(IMovieDAL _movieDAL, ILogService logService)
        {
            movieDal = _movieDAL;
            this.logService = logService;
        }
        public EntityResult Add(Movie entity)
        {
            try
            {
                bool result = movieDal.Add(entity);
                if (result)
                {
                    logService.Add(new Log { LogTypeId = 1, Message = $"Film Eklendi." });
                    return new EntityResult { Data = true, IsSuccess = true, Message = "Film Ekleme İşlemi Başarılı." };
                }
                     
                else
                {
                    logService.Add(new Log { LogTypeId = 6, Message = $"Film Eklenemedi." });
                    return new EntityResult { Data = null, IsSuccess = true, Message = "Film Eklenirken Bir Hata Oluştu." };
                }
                     
            }
            catch(Exception ex)
            {
                logService.Add(new Log { LogTypeId = 4, Message = ex.Message });
                return new EntityResult { IsSuccess = false, ErrorMessage = ex.Message, Message = "Bir Hata Oluştu." };
            }
        }

        public EntityResult AddMovie(Movie movie)
        {
            try
            {
                bool result = movieDal.AddMovie(movie);
                if (result)
                {
                    logService.Add(new Log { LogTypeId = 1, Message = $"Movie Eklendi." });
                    return new EntityResult { Data = true, IsSuccess = true, Message = "Movie Ekleme İşlemi Başarılı" };
                }

                else
                {
                    logService.Add(new Log { LogTypeId = 6, Message = $"Movie Eklenemedi." });
                    return new EntityResult { Data = false, IsSuccess = false, Message = "Movie Ekleme İşlemi Başarısız" };
                }

            }
            catch (Exception ex)
            {
                logService.Add(new Log { LogTypeId = 4, Message = ex.Message });
                return new EntityResult { IsSuccess = false, ErrorMessage = ex.Message, Message = "Movie Ekleme İşlemi Başarısız, Movie Eklenirken Bir Hata Oluştu!" };
            }
        }

        public EntityResult Delete(Movie entity)
        {
            try
            {
                bool result = movieDal.Delete(entity);
                if (result)
                {
                    logService.Add(new Log { LogTypeId = 3, Message = $"Film Silindi." });
                    return new EntityResult { Data = true, IsSuccess = true, Message = "Film Silme İşlemi Başarılı." };
                }
                     
                else
                {
                    logService.Add(new Log { LogTypeId = 7, Message = $"Film Silinemedi." });
                    return new EntityResult { Data = null, IsSuccess = true, Message = "Film Silinirken Bir Hata Oluştu." };
                }
                     
            }
            catch (Exception ex)
            {
                logService.Add(new Log { LogTypeId = 4, Message = ex.Message });
                return new EntityResult { IsSuccess = false, ErrorMessage = ex.Message, Message = "Bir Hata Oluştu." };
            }
        }

        public EntityResult GetAll(Expression<Func<Movie,bool>> expression = null,Sortable sortable = Sortable.ASC, params string[] includes)
        {
            try
            {
                List<Movie> result = movieDal.GetAll(expression, sortable, includes).ToList();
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
                Movie result = movieDal.GetById(id);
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

        public EntityResult Update(Movie entity)
        {
            try
            {
                bool result = movieDal.Update(entity);
                if (result)
                {
                    logService.Add(new Log { LogTypeId = 2, Message = $"Film Güncellendi." });
                    return new EntityResult { Data = true, IsSuccess = true, Message = "Film Güncelleme İşlemi Başarılı." };
                }
                     
                else
                {
                    logService.Add(new Log { LogTypeId = 6, Message = $"Film Güncellenemedi." });
                    return new EntityResult { Data = null, IsSuccess = true, Message = "Film Güncellenirken Bir Hata Oluştu." };
                }
                     
            }
            catch (Exception ex)
            {
                logService.Add(new Log { LogTypeId = 4, Message = ex.Message });
                return new EntityResult { IsSuccess = false, ErrorMessage = ex.Message, Message = "Güncelleme İşlemi Sırasında Bir Hata Oluştu." };
            }
        }

        public EntityResult UpdateMovie(Movie movie)
        {
            try
            {
                bool result = movieDal.UpdateMovie(movie);
                if (result)
                {
                    logService.Add(new Log { LogTypeId = 2, Message = $"Movie Güncellendi." });
                    return new EntityResult { Data = true, IsSuccess = true, Message = "Movie Güncelleme İşlemi Başarılı" };
                }

                else
                {
                    logService.Add(new Log { LogTypeId = 6, Message = $"Movie Güncellenemedi." });
                    return new EntityResult { Data = false, IsSuccess = false, Message = "Movie Güncelleme İşlemi Başarısız" };
                }

            }
            catch (Exception ex)
            {
                logService.Add(new Log { LogTypeId = 4, Message = ex.Message });
                return new EntityResult { IsSuccess = false, ErrorMessage = ex.Message, Message = "Movie Güncelleme İşlemi Başarısız, Movie Güncellenirken Bir Hata Oluştu!" };
            }
        }
    }
}
