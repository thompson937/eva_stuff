using Avalonia.Media.Imaging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ELTE.ImageDownloader.Avalonia.ViewModels
{
    public class ImageViewModel : ViewModelBase
    {
        public Bitmap Image { get; private set; }

        public DelegateCommand SaveImageCommand { get; }
        public DelegateCommand CloseCommand { get; }

        public event EventHandler<Bitmap>? SaveImage;
        public event EventHandler? Close;

        public ImageViewModel(Bitmap _img)
        {
            Image = _img;

            SaveImageCommand = new DelegateCommand(_ =>
            {
                SaveImage?.Invoke(this, Image);
            });

            CloseCommand = new DelegateCommand(_ =>
            {
                Close?.Invoke(this, EventArgs.Empty);
            });
        }
    }
}
