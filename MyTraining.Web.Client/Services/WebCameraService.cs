using MyTraining.Shared.Services;

namespace MyTraining.Web.Client.Services
{
    public class WebCameraService : ICameraService
    {
        public Task<CameraResult?> TakePhotoAsync()
        {
            return Task.FromResult<CameraResult?>(null);
        }
    }
}