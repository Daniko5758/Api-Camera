using MyTraining.Shared.Services;

namespace MyTraining.Services
{
    public class MauiCameraService : ICameraService
    {
        public async Task<CameraResult?> TakePhotoAsync()
        {
            try
            {
                if (MediaPicker.Default.IsCaptureSupported)
                {
                    FileResult? photo = await MediaPicker.Default.CapturePhotoAsync();
                    if (photo != null)
                    {
                        var stream = await photo.OpenReadAsync();
                        return new CameraResult
                        {
                            Stream = stream,
                            FileName = photo.FileName
                        };
                    }
                }
            }
            catch
            {
                // Handle error or cancel
            }
            return null;
        }
    }
}