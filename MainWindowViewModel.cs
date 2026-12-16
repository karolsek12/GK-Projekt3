using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using GK_Projekt3.Algorithms;
using Microsoft.Win32;

namespace GK_Projekt3
{

    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private int _kr;
        private int _kg;
        private int _kb;

        private int _k;

        private double _errorStrength;

        private int _chosenAlg;
        private string _chosenAlgName;

        private RelayCommand _krUp;
        private RelayCommand _krDown;
        private RelayCommand _kgUp;
        private RelayCommand _kgDown;
        private RelayCommand _kbUp;
        private RelayCommand _kbDown;

        private RelayCommand _load;
        private RelayCommand _generateTestImage;

        private RelayCommand _refresh;

        private WriteableBitmap? _originalImage;
        private WriteableBitmap? _alteredImage;

        private DitheringAlgorithm[] _algorithms = [
            new DitheringAlgorithm(AverageDitheringAlgorithm.AverageDithering,"average dithering"),
            new DitheringAlgorithm(ErrorDiffusionAlgorithm.ErrorDiffusionDithering,"error diffusion dithering"),
            new DitheringAlgorithm(OrderedDitheringAlgorithm.OrderedDitheringRandom,"ordered dithering random"),
            new DitheringAlgorithm(OrderedDitheringAlgorithm.OrderedDitheringRelative,"ordered dithering relative"),
            new DitheringAlgorithm(PopularityDitheringAlgorithm.PopularityDithering,"popularity dithering")
            ];

        public event PropertyChangedEventHandler? PropertyChanged;

        public MainWindowViewModel()
        {
            _kr = 2;
            _kg = 2;
            _kb = 2;

            _k = 1000;

            _errorStrength = 1.0;

            _chosenAlg = 0;
            _chosenAlgName = "";

            _krUp = new RelayCommand(() => Kr++, () => Kr < 256);
            _krDown = new RelayCommand(() => Kr--, () => Kr > 2);
            _kgUp = new RelayCommand(() => Kg++, () => Kg < 256);
            _kgDown = new RelayCommand(() => Kg--, () => Kg > 2);
            _kbUp = new RelayCommand(() => Kb++, () => Kb < 256);
            _kbDown = new RelayCommand(() => Kb--, () => Kb > 2);
            _load = new RelayCommand(() => LoadImage());
            _generateTestImage = new RelayCommand(() => CreateTestImage());
            _refresh = new RelayCommand(() => RefreshImage(), () => _originalImage != null);
            _originalImage = null;
            _alteredImage = null;

            PropertyChanged += ParamChanged;

        }

        private void LoadImage()
        {
            OpenFileDialog dialog = new OpenFileDialog();
            string path;

            dialog.Filter = "PNG Files (*.png)|*.png|JPEG Files (*.jpeg)|*.jpeg|JPG Files (*.jpg)|*.jpg";

            if (dialog.ShowDialog() == true)
            {
                path = dialog.FileName;
                BitmapImage bitmap = new BitmapImage(new Uri(path));
                OriginalImage = new WriteableBitmap(bitmap);
            }

            return;
        }

        private void CreateTestImage()
        {
            OriginalImage = CustomImageCreator.CreateTestImage();
        }

        private void RefreshImage()
        {
            if (_originalImage == null)
                return;
           

            int width = _originalImage.PixelWidth;
            int height = _originalImage.PixelHeight;
            int size = width*height;
            uint[] ogColors = new uint[size];
            uint[] altColors = new uint[size];


            WriteableBitmap altered;
            Int32Rect rect = new Int32Rect(0, 0, width, height);
            IntPtr buffer;

            AlgorithmParams algPar = new AlgorithmParams(_kr,_kg,_kb,_k,width,_errorStrength);

            altered = new WriteableBitmap(width, height, _originalImage.DpiX, _originalImage.DpiY, _originalImage.Format, _originalImage.Palette);
            try
            {
                _originalImage.Lock();

                unsafe { 

                    buffer = _originalImage.BackBuffer;

                    for(int i = 0; i < size; i++)
                    {
                        ogColors[i] = *((uint*)(buffer+4*i));
                    }

                }
            }
            finally
            {
                _originalImage.Unlock();
            }

            _algorithms[_chosenAlg].Algorithm.Invoke(ogColors, altColors, algPar);

            try
            {
                altered.Lock();

                unsafe
                {
                    buffer = altered.BackBuffer;

                    for(int i = 0; i < size; i++)
                    {
                        *((uint*)(buffer + 4*i)) = altColors[i];
                    }

                }
                altered.AddDirtyRect(rect);
            }
            finally
            {
                altered.Unlock();
            }
            

            AlteredImage = altered;
            ChosenAlgorithmName = _algorithms[_chosenAlg].Name;
        }

        private void ParamChanged(object? sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case nameof(Kr):
                    _krUp.RaiseCanExecuteChanged();
                    _krDown.RaiseCanExecuteChanged();
                    break;
                case nameof(Kg):
                    _kgUp.RaiseCanExecuteChanged();
                    _kgDown.RaiseCanExecuteChanged();
                    break;
                case nameof(Kb):
                    _kbUp.RaiseCanExecuteChanged();
                    _kbDown.RaiseCanExecuteChanged();
                    break;
                case nameof(OriginalImage):
                    _refresh.RaiseCanExecuteChanged();
                    break;
            }


        }

        public int Kr
        {
            set
            {
                SetProperty(ref _kr, value);
            }

            get
            {
                return _kr;
            }
        }

        public int Kg
        {
            set
            {
                SetProperty(ref _kg, value);
            }

            get
            {
                return _kg;
            }
        }

        public int Kb
        {
            set
            {
                SetProperty(ref _kb, value);
            }

            get
            {
                return _kb;
            }
        }

        public int K
        {
            set
            {
                SetProperty(ref _k, value);
            }

            get
            {
                return _k;
            }
        }

        public double ErrorStrength
        {
            set
            {
                SetProperty(ref _errorStrength, value);
            }
            get
            {
                return _errorStrength;
            }
        }

        public int ChosenAlgorithm
        {
            set
            {
                SetProperty(ref _chosenAlg, value);
            }
            get
            {
                return _chosenAlg;
            }
        }

        public string ChosenAlgorithmName
        {
            set
            {
                SetProperty(ref _chosenAlgName,value);
            }
            get
            {
                return _chosenAlgName;
            }
            

        }


        public RelayCommand KrUp => _krUp;
        public RelayCommand KrDown => _krDown;
        public RelayCommand KgUp => _kgUp;
        public RelayCommand KgDown => _kgDown;
        public RelayCommand KbUp => _kbUp;
        public RelayCommand KbDown => _kbDown;
        public RelayCommand Load => _load;
        public RelayCommand GenerateTestImage => _generateTestImage;

        public RelayCommand Refresh => _refresh;

        public WriteableBitmap? OriginalImage
        {

            set
            {
                SetProperty(ref _originalImage, value);
            }
            get
            {
                return _originalImage;
            }
        
        }

        public WriteableBitmap? AlteredImage
        {

            set
            {
                SetProperty(ref _alteredImage, value);
            }
            get
            {
                return _alteredImage;
            }

        }

        public void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void SetProperty<T>(ref T field, T value, [CallerMemberName] string? name = null)
        {
            field = value;
            OnPropertyChanged(name);
        }
    }
}
