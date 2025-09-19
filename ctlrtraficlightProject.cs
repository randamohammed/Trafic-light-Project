using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Trafic_light_Project.Properties;

namespace Trafic_light_Project
{
    public partial class ctlrtraficlightProject : UserControl
    {
        public ctlrtraficlightProject()
        {
            InitializeComponent();
        }

        public enum LightEnum { Red = 0, Green = 1, Orange = 2 };

        private LightEnum _CurrentLight = LightEnum.Red;

        public EventHandler<TraficLightEventArgs> ReadLightOn;

     
        public event EventHandler<TraficLightEventArgs> GreenLightOff;
        public void RaiseGreenLightOff()
        {
            RaiseGreenLightOff(new TraficLightEventArgs(LightEnum.Orange, _OrenegeTime));
        }
        protected virtual void RaiseGreenLightOff(TraficLightEventArgs e)
        {
            ReadLightOn?.Invoke(this, e);
        }

        public event EventHandler<TraficLightEventArgs> RedLightOff;

        public void RaiseRedLightOff()
        {
            RaiseRedLightOff(new TraficLightEventArgs(LightEnum.Orange, _OrenegeTime));
        }

        protected virtual void RaiseRedLightOff(TraficLightEventArgs e)
        {
            ReadLightOn?.Invoke(this, e);
        }


        protected virtual void RaiseRedLightOn(TraficLightEventArgs e)
        {
            ReadLightOn?.Invoke(this, e);
        }
        public void RaiseRedLightOn()
        {
            RaiseRedLightOn(new TraficLightEventArgs(LightEnum.Red, _RedTime));
        }

        public event EventHandler<TraficLightEventArgs> OrangeLightOn;
        protected virtual void RaiseOrangeLightOn(TraficLightEventArgs e)
        {
            OrangeLightOn?.Invoke(this, e);
        }
        public void RaiseOrangeLightOn()
        {
            RaiseOrangeLightOn(new TraficLightEventArgs(LightEnum.Orange, _OrenegeTime));
        }

        public event EventHandler<TraficLightEventArgs> GreenLightOn;
        protected virtual void RaiseGreenLightOn(TraficLightEventArgs e)
        {
            GreenLightOn?.Invoke(this, e);
        }
        public void RaiseGreenLightOn()
        {
            RaiseGreenLightOn(new TraficLightEventArgs(LightEnum.Green, _GreenTime));
        }
        public void Start()
        {
            _CurrentCountDownValue = GetCurrentLightTime();
            LightTimer.Start();
        }
        public void Stop()
        {
            LightTimer.Stop();
        }
        public class TraficLightEventArgs : EventArgs
        {
            public LightEnum CurrentLight { get; set; }
            public int LightDuration { get; set; }

            public TraficLightEventArgs(LightEnum currentLight, int lightDuration)
            {
                CurrentLight = currentLight;
                LightDuration = lightDuration;
            }

        }

        int _RedTime = 10;
        int _GreenTime = 20;
        int _OrenegeTime = 10;

        public int RedTime
        {
            get
            {
                return _RedTime;
               
            }
            set
            {
                _RedTime = value;
            }
        }      
        public int GreenTime
        {
            get
            {
                return _GreenTime;
            }
            set
            {
                _GreenTime = value;
            }
            
        }
        public int OrenegeTime
        {
            get
            {
                return _OrenegeTime;
            }
            set
            {
                _OrenegeTime = value;
            }
           
        }
        public LightEnum CurrentLight
        {
            get
            {
                return _CurrentLight;
            }
            set
            {
                _CurrentLight = value;
                switch(_CurrentLight)
                {
                    case LightEnum.Red:
                        {
                            pibtraficlightImage.Image = Resources.Red; 
                            lbTimeLight.ForeColor = Color.Red;
                            break;
                        }
                    case LightEnum.Orange:
                        {
                            pibtraficlightImage.Image = Resources.Orange;
                            lbTimeLight.ForeColor= Color.Orange;
                            break;
                        }
                        case LightEnum.Green:
                        {
                            pibtraficlightImage.Image = Resources.Green;
                            lbTimeLight.ForeColor = Color.Green;
                            break;
                        }
                        default:
                        pibtraficlightImage.Image = Resources.Red;
                        lbTimeLight.ForeColor = Color.Red;
                        break;
                }

            }
        }
        int _CurrentCountDownValue =0;
        private int GetCurrentLightTime()
        {
            switch (_CurrentLight)
            {
                case LightEnum.Red:
                    {
                        return RedTime;

                    }
                case LightEnum.Green:
                    {
                        return GreenTime;

                    }
                case LightEnum.Orange:
                    {
                        return OrenegeTime;
                    }
                default:
                    return RedTime;
            }
        }
        LightEnum _LightAfterOrangeGreenOrRed;
        private void _ChanageLight()
        {
            switch (_CurrentLight)
            {
                case LightEnum.Red:
                    {
                        _LightAfterOrangeGreenOrRed = LightEnum.Green;
                        CurrentLight = LightEnum.Orange;
                        _CurrentCountDownValue = OrenegeTime;
                        lbTimeLight.Text = _CurrentCountDownValue.ToString();
                        RaiseOrangeLightOn();
                        break;
                    }

                case LightEnum.Orange:
                    {
                        if(_LightAfterOrangeGreenOrRed == LightEnum.Green)
                        {
                            CurrentLight = LightEnum.Green;
                            _CurrentCountDownValue = _GreenTime;
                            lbTimeLight.Text = _CurrentCountDownValue.ToString();
                            RaiseGreenLightOn();
                        }
                        else
                        {
                            _CurrentLight = LightEnum.Red;
                            _CurrentCountDownValue = _RedTime;
                            lbTimeLight.Text = _CurrentCountDownValue.ToString();
                            RaiseRedLightOn();
                        }
                        break;
                    }
                case LightEnum.Green:
                    {
                        _LightAfterOrangeGreenOrRed = LightEnum.Red;
                        _CurrentLight = LightEnum.Orange;
                        _CurrentCountDownValue = OrenegeTime;
                        lbTimeLight.Text = _CurrentCountDownValue.ToString();
                        RaiseOrangeLightOn();
                        break;
                    }
                default:
                    pibtraficlightImage.Image = Resources.Red;
                    break;
            }
        }
        private void LightTimer_Tick(object sender, EventArgs e)
        {
            lbTimeLight.Text = _CurrentCountDownValue.ToString();
            if (_CurrentCountDownValue == 0)
            {
                _ChanageLight();
            }
            else
            {

                --_CurrentCountDownValue; 
            }
        }
    }
}
