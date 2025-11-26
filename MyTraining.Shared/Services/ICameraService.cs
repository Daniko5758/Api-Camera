using System.IO;
using System.Threading.Tasks;

namespace MyTraining.Shared.Services
{

    public class CameraResult
    {
        public Stream? Stream { get; set; }
        public string FileName { get; set; } = "";
    }

    public interface ICameraService
    {
        Task<CameraResult?> TakePhotoAsync();
    }
}