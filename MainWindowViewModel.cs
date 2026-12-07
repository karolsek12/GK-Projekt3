using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace GK_Projekt3
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private byte _kr;
        private byte _kg;
        private byte _kb;

        private long _k;

        private RelayCommand _krUp;
        private RelayCommand _krDown;
        private RelayCommand _kgUp;
        private RelayCommand _kgDown;
        private RelayCommand _kbUp;
        private RelayCommand _kbDown;


        public event PropertyChangedEventHandler? PropertyChanged;

        public MainWindowViewModel()
        {
            _kr = 255;
            _kg = 255;
            _kb = 255;

            _k = 255*255*255;

            _krUp = new RelayCommand(() => Kr++, () => Kr < byte.MaxValue);
            _krDown = new RelayCommand(() => Kr--, () => Kr > 1);
            _kgUp = new RelayCommand(() => Kg++, () => Kg < byte.MaxValue);
            _kgDown = new RelayCommand(() => Kg--, () => Kg > 1);
            _kbUp = new RelayCommand(() => Kb++, () => Kb < byte.MaxValue);
            _kbDown = new RelayCommand(() => Kb--, () => Kb > 1);

            PropertyChanged += ParamChanged;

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
            }

        }

        public byte Kr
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

        public byte Kg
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

        public byte Kb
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

        public RelayCommand KrUp => _krUp;
        public RelayCommand KrDown => _krDown;
        public RelayCommand KgUp => _kgUp;
        public RelayCommand KgDown => _kgDown;
        public RelayCommand KbUp => _kbUp;
        public RelayCommand KbDown => _kbDown;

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
