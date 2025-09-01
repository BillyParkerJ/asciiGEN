using Microsoft.Win32;
using System.Drawing;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace AsciiGEN
{
    public class ViewModel : INotifyPropertyChanged
    {
        public ViewModel() 
        {
            ImageSource = String.Empty;
            ASCII_TEXT = String.Empty;
        }


        #region Implement INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler handler = this.PropertyChanged;
            if (handler != null)
            {
                var e = new PropertyChangedEventArgs(propertyName);
                handler(this, e);
            }
        }
        #endregion

        #region Properties
        private string _imageSource;
        public string ImageSource
        {
            get 
            { 
                if (_imageSource == null)
                {
                    _imageSource = string.Empty;
                }
                return _imageSource;
            }
            set
            {
                _imageSource = value;
                OnPropertyChanged("ImageSource");
            }
        }


        private string _ascii_Text;
        public string ASCII_TEXT
        {
            get
            {
                if (_ascii_Text == null)
                {
                    _ascii_Text = string.Empty;
                }
                return _ascii_Text;
            }
            set
            {
                _ascii_Text = value;
                OnPropertyChanged("ASCII_TEXT");
            }
        }
        #endregion


        public void GetImageFile()
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Image files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

            if (dialog.ShowDialog() == true)
            {
                ImageSource = dialog.FileName;
            }
            else
            {
                ImageSource = string.Empty;
            }          
        }


        public void ConvBitsToText()
        {
            string ascii_img_text = string.Empty;
            System.Drawing.Image img = null; 
            
            int targetOutputWidth = 100; // Desired output width in characters
            float charAspectRatio = 2.0f; // Typical console character aspect ratio (height:width)

            Bitmap bmp = new Bitmap(ImageSource);
            int height = bmp.Height;
            int width = bmp.Width;

            // Calculate block size 
            int chunkWidth = Math.Max(1, bmp.Width / targetOutputWidth);
            int chunkHeight = Math.Max(1, (int)(chunkWidth * charAspectRatio));


            StringBuilder sb = new StringBuilder();

            //Brightness 0 - 25: @ (darkest)
            //Brightness 26 - 50: #
            //Brightness 51 - 75: +
            //Brightness 76 - 100: . (lightest)
            for (int y = 0; y < bmp.Height; y += chunkHeight)
            {
                for (int x = 0; x < bmp.Width; x += chunkWidth)
                {
                    float totalBrightness = 0;
                    int pixelCount = 0;

                    for (int dy = 0; dy < chunkHeight; dy++)
                    {
                        for (int dx = 0; dx < chunkWidth; dx++)
                        {
                            int pixelX = x + dx;
                            int pixelY = y + dy;

                            // Avoid going out of bounds
                            if (pixelX < bmp.Width && pixelY < bmp.Height)
                            {
                                System.Drawing.Color pixel = bmp.GetPixel(pixelX, pixelY);
                                float brightness = pixel.GetBrightness(); // Or use luminance if preferred
                                totalBrightness += brightness;
                                pixelCount++;
                            }
                        }
                    }

                    // Compute average brightness for the chunk
                    float avgBrightness = (totalBrightness / pixelCount);

                    char[] asciiChars = new char[]
                    {
                        '$', '@', 'B', '%', '8', '&', 'W', 'M', '#', '*',
                        'o', 'a', 'h', 'k', 'b', 'd', 'p', 'q', 'w', 'm',
                        'Z', 'O', '0', 'Q', 'L', 'C', 'J', 'U', 'Y', 'X',
                        'z', 'c', 'v', 'u', 'n', 'x', 'r', 'j', 'f', 't',
                        '/', '\\', '|', '(', ')', '1', '{', '}', '[', ']',
                        '?', '-', '_', '+', '~', '<', '>', 'i', '!', 'l',
                        'I', ';', ':', ',', '"', '^', '`', '\'', '.', ' '
                    };

                    // avgBrightness is a float between 0.0 and 1.0
                    int index = (int)(avgBrightness * (asciiChars.Length - 1));
                    sb.Append(asciiChars[index]);
                }
                sb.Append("\n");
            }
            ASCII_TEXT = sb.ToString();
        }

        public static Bitmap ResizeImage(System.Drawing.Image image, int width, int height)
        {
            var destRect = new Rectangle(0, 0, width, height);
            var destImage = new Bitmap(width, height);

            destImage.SetResolution(image.HorizontalResolution, image.VerticalResolution);

            using (var graphics = Graphics.FromImage(destImage))
            {
                graphics.CompositingMode = CompositingMode.SourceCopy;
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                using (var wrapMode = new ImageAttributes())
                {
                    wrapMode.SetWrapMode(WrapMode.TileFlipXY);
                    graphics.DrawImage(image, destRect, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, wrapMode);
                }
            }
            return destImage;
        }

        public void CopyToClipboard(string text)
        {
            if (!String.IsNullOrWhiteSpace(text))
            {
                Clipboard.SetText(text, TextDataFormat.Text);
                MessageBox.Show("Result has been copied to Clipboard!", "ASCII copied", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("No Text to copy", "Copy failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
