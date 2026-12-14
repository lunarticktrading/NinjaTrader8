#region Using declarations
using NinjaTrader.Cbi;
using NinjaTrader.Gui;
using NinjaTrader.Gui.Chart;
using NinjaTrader.Gui.Tools;
using NinjaTrader.NinjaScript.DrawingTools;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using System.Xml.Serialization;
#endregion

//This namespace holds Indicators in this folder and is required. Do not change it. 
namespace NinjaTrader.NinjaScript.Indicators.LunarTick
{
    namespace WaddahAttarExplosionEnums
    {
        public enum MATypeEnum
        {
            SMA,
            EMA
        }
    }

    [Gui.CategoryOrder("Parameters", 1)]
    [Gui.CategoryOrder("Display", 2)]
    [Gui.CategoryOrder("Signals", 3)]
    [Gui.CategoryOrder("Developer", 4)]
    [TypeConverter("NinjaTrader.NinjaScript.Indicators.LunarTick.WaddahAttarExplosionTypeConverter")]
    public class WaddahAttarExplosion : Indicator
	{
        #region Constants

        public const string Version = "1.0.0";

        #endregion

        #region Members

        private ATR _atr;
        private Brush _backgroundUptrendBrush;
        private Brush _backgroundDowntrendBrush;

        #endregion

        #region Properties

        [Display(Name = "Sensitivity", Order = 1, GroupName = "Parameters")]
        public double Sensitivity
        { get; set; }

        [Display(Name = "MACD: Fast MA Type", Order = 2, GroupName = "Parameters")]
        public NinjaTrader.NinjaScript.Indicators.LunarTick.WaddahAttarExplosionEnums.MATypeEnum MACDFastMAType
        { get; set; }

        [Display(Name = "MACD: Fast Period", Order = 3, GroupName = "Parameters")]
        public int MACDFastPeriod
        { get; set; }

        [RefreshProperties(RefreshProperties.All)]
        [Display(Name = "MACD: Fast Smoothing Enabled", Order = 4, GroupName = "Parameters")]
        public bool MACDFastSmoothingEnabled
        { get; set; }

        [Display(Name = "MACD: Fast Smoothing Method", Order = 5, GroupName = "Parameters")]
        public NinjaTrader.NinjaScript.Indicators.LunarTick.WaddahAttarExplosionEnums.MATypeEnum MACDFastSmoothingMethod
        { get; set; }

        [Display(Name = "MACD: Fast Smoothing Period", Order = 6, GroupName = "Parameters")]
        public int MACDFastSmoothingPeriod
        { get; set; }

        [Display(Name = "MACD: Slow MA Type", Order = 7, GroupName = "Parameters")]
        public NinjaTrader.NinjaScript.Indicators.LunarTick.WaddahAttarExplosionEnums.MATypeEnum MACDSlowMAType
        { get; set; }

        [Display(Name = "MACD: Slow Period", Order = 8, GroupName = "Parameters")]
        public int MACDSlowPeriod
        { get; set; }

        [RefreshProperties(RefreshProperties.All)]
        [Display(Name = "MACD: Slow Smoothing Enabled", Order = 9, GroupName = "Parameters")]
        public bool MACDSlowSmoothingEnabled
        { get; set; }

        [Display(Name = "MACD: Slow Smoothing Method", Order = 10, GroupName = "Parameters")]
        public NinjaTrader.NinjaScript.Indicators.LunarTick.WaddahAttarExplosionEnums.MATypeEnum MACDSlowSmoothingMethod
        { get; set; }

        [Display(Name = "MACD: Slow Smoothing Period", Order = 11, GroupName = "Parameters")]
        public int MACDSlowSmoothingPeriod
        { get; set; }

        [Display(Name = "Bollinger: Period", Order = 12, GroupName = "Parameters")]
        public int BollingerPeriod
        { get; set; }

        [Display(Name = "Bollinger: StdDev Multiplier", Order = 13, GroupName = "Parameters")]
        public double BollingerStdDevMultiplier
        { get; set; }

        [RefreshProperties(RefreshProperties.All)]
        [Display(Name = "Bollinger: StdDev Smoothing Enabled", Order = 14, GroupName = "Parameters")]
        public bool BollingerStdDevSmoothingEnabled
        { get; set; }

        [Display(Name = "Bollinger: StdDev Smoothing Method", Order = 15, GroupName = "Parameters")]
        public NinjaTrader.NinjaScript.Indicators.LunarTick.WaddahAttarExplosionEnums.MATypeEnum BollingerStdDevSmoothingMethod
        { get; set; }

        [Display(Name = "Bollinger: StdDev Smoothing Period", Order = 16, GroupName = "Parameters")]
        public int BollingerStdDevSmoothingPeriod
        { get; set; }

        [Display(Name = "DeadZone Filter Enabled", Order = 17, GroupName = "Parameters")]
        public bool DeadZoneFilterEnabled
        { get; set; }

        [Display(Name = "Zone: Multiplier Dead", Order = 18, GroupName = "Parameters")]
        public double ZoneMultiplierDead
        { get; set; }

        [Display(Name = "Zone: Multiplier Tolerance", Order = 19, GroupName = "Parameters")]
        public double ZoneMultiplierTolerance
        { get; set; }

        [Display(Name = "Zone: ATR Period", Order = 20, GroupName = "Parameters")]
        public int ZoneATRPeriod
        { get; set; }

        [RefreshProperties(RefreshProperties.All)]
        [Display(Name = "Plot MACD Diff Bullish: Enabled", Order = 1, GroupName = "Display")]
        public bool PlotMACDDiffBullishEnabled
        { get; set; }

        [XmlIgnore]
        [Display(Name = "Plot MACD Diff Bullish: Low", Order = 2, GroupName = "Display")]
        public Brush PlotMACDDiffBullishLowBrush
        { get; set; }

        [Browsable(false)]
        public string PlotMACDDiffBullishLowBrushSerializable
        {
            get { return Serialize.BrushToString(PlotMACDDiffBullishLowBrush); }
            set { PlotMACDDiffBullishLowBrush = Serialize.StringToBrush(value); }
        }

        [XmlIgnore]
        [Display(Name = "Plot MACD Diff Bullish: High Rise", Order = 3, GroupName = "Display")]
        public Brush PlotMACDDiffBullishHighRiseBrush
        { get; set; }

        [Browsable(false)]
        public string PlotMACDDiffBullishHighRiseBrushSerializable
        {
            get { return Serialize.BrushToString(PlotMACDDiffBullishHighRiseBrush); }
            set { PlotMACDDiffBullishHighRiseBrush = Serialize.StringToBrush(value); }
        }

        [XmlIgnore]
        [Display(Name = "Plot MACD Diff Bullish: High Fall", Order = 4, GroupName = "Display")]
        public Brush PlotMACDDiffBullishHighFallBrush
        { get; set; }

        [Browsable(false)]
        public string PlotMACDDiffBullishHighFallBrushSerializable
        {
            get { return Serialize.BrushToString(PlotMACDDiffBullishHighFallBrush); }
            set { PlotMACDDiffBullishHighFallBrush = Serialize.StringToBrush(value); }
        }

        [RefreshProperties(RefreshProperties.All)]
        [Display(Name = "Plot MACD Diff Bearish: Enabled", Order = 5, GroupName = "Display")]
        public bool PlotMACDDiffBearishEnabled
        { get; set; }

        [XmlIgnore]
        [Display(Name = "Plot MACD Diff Bearish: Low", Order = 6, GroupName = "Display")]
        public Brush PlotMACDDiffBearishLowBrush
        { get; set; }

        [Browsable(false)]
        public string PlotMACDDiffBearishLowBrushSerializable
        {
            get { return Serialize.BrushToString(PlotMACDDiffBearishLowBrush); }
            set { PlotMACDDiffBearishLowBrush = Serialize.StringToBrush(value); }
        }

        [XmlIgnore]
        [Display(Name = "Plot MACD Diff Bearish: High Rise", Order = 7, GroupName = "Display")]
        public Brush PlotMACDDiffBearishHighRiseBrush
        { get; set; }

        [Browsable(false)]
        public string PlotMACDDiffBearishHighRiseBrushSerializable
        {
            get { return Serialize.BrushToString(PlotMACDDiffBearishHighRiseBrush); }
            set { PlotMACDDiffBearishHighRiseBrush = Serialize.StringToBrush(value); }
        }

        [XmlIgnore]
        [Display(Name = "Plot MACD Diff Bearish: High Fall", Order = 8, GroupName = "Display")]
        public Brush PlotMACDDiffBearishHighFallBrush
        { get; set; }

        [Browsable(false)]
        public string PlotMACDDiffBearishHighFallBrushSerializable
        {
            get { return Serialize.BrushToString(PlotMACDDiffBearishHighFallBrush); }
            set { PlotMACDDiffBearishHighFallBrush = Serialize.StringToBrush(value); }
        }

        [RefreshProperties(RefreshProperties.All)]
        [Display(Name = "Plot Explosion: Enabled", Order = 9, GroupName = "Display")]
        public bool PlotExplosionEnabled
        { get; set; }

        [XmlIgnore]
        [Display(Name = "Plot Explosion: Rise", Order = 10, GroupName = "Display")]
        public Brush PlotExplosionRiseBrush
        { get; set; }

        [Browsable(false)]
        public string PlotExplosionRiseBrushSerializable
        {
            get { return Serialize.BrushToString(PlotExplosionRiseBrush); }
            set { PlotExplosionRiseBrush = Serialize.StringToBrush(value); }
        }

        [XmlIgnore]
        [Display(Name = "Plot Explosion: Fall", Order = 11, GroupName = "Display")]
        public Brush PlotExplosionFallBrush
        { get; set; }

        [Browsable(false)]
        public string PlotExplosionFallBrushSerializable
        {
            get { return Serialize.BrushToString(PlotExplosionFallBrush); }
            set { PlotExplosionFallBrush = Serialize.StringToBrush(value); }
        }

        [RefreshProperties(RefreshProperties.All)]
        [Display(Name = "Background: Enabled", Order = 12, GroupName = "Display")]
        public bool BackgroundEnabled
        { get; set; }

        [XmlIgnore]
        [Display(Name = "Background: Uptrend", Order = 13, GroupName = "Display")]
        public Brush BackgroundUptrendBrush
        { get; set; }

        [Browsable(false)]
        public string BackgroundUptrendBrushSerializable
        {
            get { return Serialize.BrushToString(BackgroundUptrendBrush); }
            set { BackgroundUptrendBrush = Serialize.StringToBrush(value); }
        }

        [XmlIgnore]
        [Display(Name = "Background: Downtrend", Order = 14, GroupName = "Display")]
        public Brush BackgroundDowntrendBrush
        { get; set; }

        [Browsable(false)]
        public string BackgroundDowntrendBrushSerializable
        {
            get { return Serialize.BrushToString(BackgroundDowntrendBrush); }
            set { BackgroundDowntrendBrush = Serialize.StringToBrush(value); }
        }

        [Range(0, 100)]
        [Display(Name = "Background: Opacity", Order = 15, GroupName = "Display")]
        public int BackgroundOpacity
        { get; set; }

        [Display(Name = "Signals: Enabled", Order = 1, GroupName = "Signals")]
        public bool SignalsEnabled
        { get; set; }

        [ReadOnly(true)]
        [XmlIgnore]
        [Display(Name = "Version", Description = "Version information.", Order = 1, GroupName = "Developer")]
        public string VersionInformation
        { get; set; }

        [Display(Name = "Debug", Description = "Toggle debug logging.", Order = 2, GroupName = "Developer")]
        public bool Debug
        { get; set; }

        [Browsable(false)]
        [XmlIgnore]
        public Series<double> MACDDiffBullish
        {
            get { return Values[0]; }
        }

        [Browsable(false)]
        [XmlIgnore]
        public Series<double> MACDDiffBearish
        {
            get { return Values[1]; }
        }

        [Browsable(false)]
        [XmlIgnore]
        public Series<double> Explosion
        {
            get { return Values[2]; }
        }

        [Browsable(false)]
        [XmlIgnore]
        public Series<double> ToleranceZone
        {
            get { return Values[3]; }
        }

        [Browsable(false)]
        [XmlIgnore]
        public Series<double> DeadZone
        {
            get { return Values[4]; }
        }

        [Browsable(false)]
        [XmlIgnore]
        public Series<double> SignalTrend
        {
            get { return Values[5]; }
        }

        [Browsable(false)]
        [XmlIgnore]
        public Series<double> SignalTrade
        {
            get { return Values[6]; }
        }

        [Browsable(false)]
        [XmlIgnore]
        public Series<double> SignalExplosion
        {
            get { return Values[7]; }
        }

        [Browsable(false)]
        [XmlIgnore]
        public Series<double> SignalMACDDiffBullish
        {
            get { return Values[8]; }
        }

        [Browsable(false)]
        [XmlIgnore]
        public Series<double> SignalMACDDiffBearish
        {
            get { return Values[9]; }
        }

        #endregion

        #region Indicator methods

        protected override void OnStateChange()
		{
			if (State == State.SetDefaults)
			{
				Description									= @"";
				Name										= "Waddah Attar Explosion";
				Calculate									= Calculate.OnPriceChange;
				IsOverlay									= false;
				DisplayInDataBox							= true;
				DrawOnPricePanel							= true;
				DrawHorizontalGridLines						= true;
				DrawVerticalGridLines						= true;
				PaintPriceMarkers							= true;
				ScaleJustification							= NinjaTrader.Gui.Chart.ScaleJustification.Right;
				//Disable this property if your indicator requires custom values that cumulate with each new market data event. 
				//See Help Guide for additional information.
				IsSuspendedWhileInactive					= true;
                IsAutoScale                                 = true;
                ShowTransparentPlotsInDataBox               = true;

                Sensitivity = 150;

                MACDFastMAType = WaddahAttarExplosionEnums.MATypeEnum.EMA;
                MACDFastPeriod = 20;
                MACDFastSmoothingEnabled = true;
                MACDFastSmoothingMethod = WaddahAttarExplosionEnums.MATypeEnum.EMA;
                MACDFastSmoothingPeriod = 7;

                MACDSlowMAType = WaddahAttarExplosionEnums.MATypeEnum.EMA;
                MACDSlowPeriod = 40;
                MACDSlowSmoothingEnabled = true;
                MACDSlowSmoothingMethod = WaddahAttarExplosionEnums.MATypeEnum.EMA;
                MACDSlowSmoothingPeriod = 7;

				BollingerPeriod = 20;
                BollingerStdDevMultiplier = 2.0;
                BollingerStdDevSmoothingEnabled = true;
                BollingerStdDevSmoothingMethod = WaddahAttarExplosionEnums.MATypeEnum.EMA;
                BollingerStdDevSmoothingPeriod = 7;

                DeadZoneFilterEnabled = false;
				ZoneMultiplierDead = 6;
                ZoneMultiplierTolerance = 1;
                ZoneATRPeriod = 100;

                PlotMACDDiffBullishEnabled = true;
                PlotMACDDiffBullishLowBrush = new SolidColorBrush(Color.FromRgb(0, 77, 0));
                PlotMACDDiffBullishLowBrush.Freeze();
                PlotMACDDiffBullishHighRiseBrush = new SolidColorBrush(Color.FromRgb(0, 255, 0));
                PlotMACDDiffBullishHighRiseBrush.Freeze();
                PlotMACDDiffBullishHighFallBrush = new SolidColorBrush(Color.FromRgb(0, 153, 0));
                PlotMACDDiffBullishHighFallBrush.Freeze();

                PlotMACDDiffBearishEnabled = true;
                PlotMACDDiffBearishLowBrush = new SolidColorBrush(Color.FromRgb(77, 0, 0));
                PlotMACDDiffBearishLowBrush.Freeze();
                PlotMACDDiffBearishHighRiseBrush = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                PlotMACDDiffBearishHighRiseBrush.Freeze();
                PlotMACDDiffBearishHighFallBrush = new SolidColorBrush(Color.FromRgb(153, 0, 0));
                PlotMACDDiffBearishHighFallBrush.Freeze();

                PlotExplosionEnabled = true;
                PlotExplosionRiseBrush = new SolidColorBrush(Color.FromRgb(0, 255, 255));
                PlotExplosionRiseBrush.Freeze();
                PlotExplosionFallBrush = new SolidColorBrush(Color.FromRgb(255, 0, 255));
                PlotExplosionFallBrush.Freeze();

                BackgroundEnabled = false;
                BackgroundUptrendBrush = new SolidColorBrush(Color.FromRgb(0, 77, 0));
                BackgroundUptrendBrush.Freeze();
                BackgroundDowntrendBrush = new SolidColorBrush(Color.FromRgb(77, 0, 0));
                BackgroundDowntrendBrush.Freeze();
                BackgroundOpacity = 30;

                SignalsEnabled = false;

                VersionInformation = $"{Version} - {Assembly.GetAssembly(typeof(WaddahAttarExplosion)).GetName().Version}";
                Debug = false;

                SolidColorBrush bullishBrush = new SolidColorBrush(Color.FromRgb(0, 255, 0));
                bullishBrush.Freeze();
                SolidColorBrush bearishBrush = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                bearishBrush.Freeze();

                AddPlot(new Stroke(bullishBrush, 1), PlotStyle.Bar, "MACD Diff Bullish");
                AddPlot(new Stroke(bearishBrush, 1), PlotStyle.Bar, "MACD Diff Bearish");
                AddPlot(new Stroke(Brushes.Yellow, 4), PlotStyle.Line, "Explosion");
                AddPlot(new Stroke(Brushes.White, DashStyleHelper.Dot, 2), PlotStyle.Line, "Tolerance Zone");
                AddPlot(new Stroke(Brushes.DarkRed, DashStyleHelper.Dot, 2), PlotStyle.Line, "Dead Zone");

                AddPlot(Brushes.Transparent, "Signal: Trend");
                AddPlot(Brushes.Transparent, "Signal: Trade");
                AddPlot(Brushes.Transparent, "Signal: Explosion");
                AddPlot(Brushes.Transparent, "Signal: MACD Diff Bullish");
                AddPlot(Brushes.Transparent, "Signal: MACD Diff Bearish");

                AddLine(Brushes.LightGray, 0, "Zero");
            }
            else if (State == State.Configure)
			{
                _atr = ATR(ZoneATRPeriod);

                _backgroundUptrendBrush = BackgroundUptrendBrush.Clone();
                _backgroundUptrendBrush.Opacity = BackgroundOpacity / 100.0;
                _backgroundUptrendBrush.Freeze();

                _backgroundDowntrendBrush = BackgroundDowntrendBrush.Clone();
                _backgroundDowntrendBrush.Opacity = BackgroundOpacity / 100.0;
                _backgroundDowntrendBrush.Freeze();
            }
        }

		protected override void OnBarUpdate()
		{
            if (CurrentBar < MACDFastPeriod)
                return;
            if (CurrentBar < MACDFastSmoothingPeriod)
                return;
            if (CurrentBar < MACDSlowPeriod)
                return;
            if (CurrentBar < MACDSlowSmoothingPeriod)
                return;
            if (CurrentBar < BollingerPeriod)
                return;
            if (CurrentBar < BollingerStdDevSmoothingPeriod)
                return;
            if (CurrentBar < ZoneATRPeriod)
                return;

            double t1 = (CalculateMACD(0) - CalculateMACD(1)) * Sensitivity;
            double e1 = CalculateBBUpper(0) - CalculateBBLower(0);

            MACDDiffBullish[0] = (t1 >= 0) ? t1 : 0;
            MACDDiffBearish[0] = (t1 < 0) ? (-1 * t1) : 0;
            Explosion[0] = e1;

            if (PlotMACDDiffBullishEnabled)
            {
                if (MACDDiffBullish[0] < Explosion[0])
                    PlotBrushes[0][0] = PlotMACDDiffBullishLowBrush;
                else
                    PlotBrushes[0][0] = (MACDDiffBullish[0] < MACDDiffBullish[1]) ? PlotMACDDiffBullishHighFallBrush : PlotMACDDiffBullishHighRiseBrush;

                if (MACDDiffBearish[0] < Explosion[0])
                    PlotBrushes[1][0] = PlotMACDDiffBearishLowBrush;
                else
                    PlotBrushes[1][0] = (MACDDiffBearish[0] < MACDDiffBearish[1]) ? PlotMACDDiffBearishHighFallBrush : PlotMACDDiffBearishHighRiseBrush;
            }

            if (PlotExplosionEnabled)
            {
                PlotBrushes[2][0] = (Explosion[0] > Explosion[1]) ? PlotExplosionRiseBrush : ((Explosion[0] < Explosion[1]) ? PlotExplosionFallBrush : PlotBrushes[2][1]);
            }

            DeadZone[0] = _atr[0] * ZoneMultiplierDead;
            ToleranceZone[0] = _atr[0] * ZoneMultiplierTolerance;

            bool trendUp = MACDDiffBullish[0] > ToleranceZone[0];
            bool trendDown = MACDDiffBearish[0] > ToleranceZone[0];

            if (BackgroundEnabled)
            {
                if (trendUp)
                    BackBrushesAll[0] = _backgroundUptrendBrush;
                else if (trendDown)
                    BackBrushesAll[0] = _backgroundDowntrendBrush;
                else
                    BackBrushesAll[0] = BackBrushesAll[1];
            }

            // Signal plots.
            SignalTrend[0] = 0;
            if (trendUp)
                SignalTrend[0] = 1;
            else if (trendDown)
                SignalTrend[0] = -1;
            else
                SignalTrend[0] = SignalTrend[1];

            SignalTrade[0] = 0;
            if (SignalTrend[0] == 1 && SignalTrend[1] != 1 && (!DeadZoneFilterEnabled || (DeadZoneFilterEnabled && MACDDiffBullish[0] >= DeadZone[0])))
                SignalTrade[0] = 1; // Uptrend starting
            else if (SignalTrend[0] == -1 && SignalTrend[1] != -1 && (!DeadZoneFilterEnabled || (DeadZoneFilterEnabled && MACDDiffBearish[0] >= DeadZone[0])))
                SignalTrade[0] = -1; // Downtrend starting

            SignalExplosion[0] = 0;
            if (Explosion[0] > Explosion[1])
                SignalExplosion[0] = 1;     // Rising explosion line
            else if (Explosion[0] < Explosion[1])
                SignalExplosion[0] = -1;    // Falling explosion line
            else
                SignalExplosion[0] = SignalExplosion[1];

            SignalMACDDiffBullish[0] = 0;
            if (trendUp)
            {
                if (MACDDiffBullish[0] < Explosion[0])
                    SignalMACDDiffBullish[0] = 1;
                else
                    SignalMACDDiffBullish[0] = (MACDDiffBullish[0] < MACDDiffBullish[1]) ? 2 : 3;
            }

            SignalMACDDiffBearish[0] = 0;
            if (trendDown)
            {
                if (MACDDiffBearish[0] < Explosion[0])
                    SignalMACDDiffBearish[0] = 1;
                else
                    SignalMACDDiffBearish[0] = (MACDDiffBearish[0] < MACDDiffBearish[1]) ? 2 : 3;
            }

            // Markers
            if (Calculate == Calculate.OnBarClose || IsFirstTickOfBar)
            {
                int barsAgo = (Calculate == Calculate.OnBarClose) ? 0 : 1;

                int DrawSize = 20;
                int DrawOffset = 1;
                SimpleFont font = new SimpleFont("Arial", DrawSize);

                // Check for LONG entry.
                if (SignalsEnabled && (SignalTrade[barsAgo] == 1))
                {
                    string label = "\u25B2\nWAE";
                    int numLines = 2;
                    int yOffset = (int)(((numLines * font.TextFormatHeight) / 2.0) + (DrawOffset * font.TextFormatHeight));
                    Draw.Text(this, $"WaddahAttarExplosion_LongEntry{CurrentBar - barsAgo}", false, label, barsAgo, Low[barsAgo], -yOffset, Plots[0].Brush, font, TextAlignment.Center, Brushes.Transparent, Brushes.Transparent, 0);
                }
                // Check for SHORT entry.
                else if (SignalsEnabled && (SignalTrade[barsAgo] == -1))
                {
                    string label = "WAE\n\u25BC";
                    int numLines = 2;
                    int yOffset = (int)(((numLines * font.TextFormatHeight) / 2.0) + (DrawOffset * font.TextFormatHeight));
                    Draw.Text(this, $"WaddahAttarExplosion_ShortEntry{CurrentBar - barsAgo}", false, label, barsAgo, High[barsAgo], yOffset, Plots[1].Brush, font, TextAlignment.Center, Brushes.Transparent, Brushes.Transparent, 0);
                }
            }
        }

        public override void OnCalculateMinMax()
        {
            double maxValue = 0;

            // For performance optimization, only loop through what is viewable on the chart
            for (int index = ChartBars.FromIndex; index <= ChartBars.ToIndex; index++)
            {
                // since using Close[0] is not guaranteed to be in sync
                // retrieve "Close" value at the current viewable range index
                maxValue = Math.Max(Math.Max(MACDDiffBullish.GetValueAt(index), MACDDiffBearish.GetValueAt(index)), maxValue);
            }

            MinValue = 0;
            MaxValue = maxValue;
        }

        #endregion

        #region Private methods

        private double CalculateMACD(int barsAgo)
        {
            double fastMA;
            if (MACDFastSmoothingEnabled)
            {
                if (MACDFastSmoothingMethod == WaddahAttarExplosionEnums.MATypeEnum.EMA)
                {
                    fastMA = EMA(((MACDFastMAType == WaddahAttarExplosionEnums.MATypeEnum.EMA) ? EMA(MACDFastPeriod) : SMA(MACDFastPeriod)), MACDFastSmoothingPeriod)[barsAgo];
                }
                else
                {
                    fastMA = SMA(((MACDFastMAType == WaddahAttarExplosionEnums.MATypeEnum.EMA) ? EMA(MACDFastPeriod) : SMA(MACDFastPeriod)), MACDFastSmoothingPeriod)[barsAgo];
                }
            }
            else
            {
                fastMA = (MACDFastMAType == WaddahAttarExplosionEnums.MATypeEnum.EMA) ? EMA(MACDFastPeriod)[barsAgo] : SMA(MACDFastPeriod)[barsAgo];
            }

            double slowMA;
            if (MACDSlowSmoothingEnabled)
            {
                if (MACDSlowSmoothingMethod == WaddahAttarExplosionEnums.MATypeEnum.EMA)
                {
                    slowMA = EMA(((MACDSlowMAType == WaddahAttarExplosionEnums.MATypeEnum.EMA) ? EMA(MACDSlowPeriod) : SMA(MACDSlowPeriod)), MACDSlowSmoothingPeriod)[barsAgo];
                }
                else
                {
                    slowMA = SMA(((MACDSlowMAType == WaddahAttarExplosionEnums.MATypeEnum.EMA) ? EMA(MACDSlowPeriod) : SMA(MACDSlowPeriod)), MACDSlowSmoothingPeriod)[barsAgo];
                }
            }
            else
            {
                slowMA = (MACDSlowMAType == WaddahAttarExplosionEnums.MATypeEnum.EMA) ? EMA(MACDSlowPeriod)[barsAgo] : SMA(MACDSlowPeriod)[barsAgo];
            }

            return fastMA - slowMA;
        }

        double CalculateBBUpper(int barsAgo)
        {
            double basis = SMA(BollingerPeriod)[barsAgo];
            double stdDev;
            if (BollingerStdDevSmoothingEnabled)
            {
                if (BollingerStdDevSmoothingMethod == WaddahAttarExplosionEnums.MATypeEnum.EMA)
                {
                    stdDev = EMA(StdDev(BollingerPeriod), BollingerStdDevSmoothingPeriod)[barsAgo];
                }
                else
                {
                    stdDev = SMA(StdDev(BollingerPeriod), BollingerStdDevSmoothingPeriod)[barsAgo];
                }
            }
            else
            {
                stdDev = StdDev(BollingerPeriod)[barsAgo];
            }
            double dev = BollingerStdDevMultiplier * stdDev;
            return basis + dev;
        }

        double CalculateBBLower(int barsAgo)
        {
            double basis = SMA(BollingerPeriod)[barsAgo];
            double stdDev;
            if (BollingerStdDevSmoothingEnabled)
            {
                if (BollingerStdDevSmoothingMethod == WaddahAttarExplosionEnums.MATypeEnum.EMA)
                {
                    stdDev = EMA(StdDev(BollingerPeriod), BollingerStdDevSmoothingPeriod)[barsAgo];
                }
                else
                {
                    stdDev = SMA(StdDev(BollingerPeriod), BollingerStdDevSmoothingPeriod)[barsAgo];
                }
            }
            else
            {
                stdDev = StdDev(BollingerPeriod)[barsAgo];
            }
            double dev = BollingerStdDevMultiplier * stdDev;
            return basis - dev;
        }

        private void DebugPrint(string msg)
        {
            if (Debug)
            {
                if (Instrument != null && !string.IsNullOrWhiteSpace(Instrument.FullName))
                    Print($"WaddahAttarExplosion[{Instrument.FullName}]: {msg}");
                else
                    Print($"WaddahAttarExplosion: {msg}");
            }
        }

        #endregion
    }

    public class WaddahAttarExplosionTypeConverter : IndicatorBaseConverter
    {
        public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object component, Attribute[] attrs)
        {
            // We need the indicator instance which actually exists on the grid
            WaddahAttarExplosion indicator = component as WaddahAttarExplosion;

            // base.GetProperties ensures we have all the properties (and associated property grid editors)
            // NinjaTrader internal logic determines for a given indicator
            PropertyDescriptorCollection propertyDescriptorCollection = base.GetPropertiesSupported(context)
                                                                        ? base.GetProperties(context, component, attrs)
                                                                        : TypeDescriptor.GetProperties(component, attrs);

            if (indicator == null || propertyDescriptorCollection == null)
                return propertyDescriptorCollection;


            // Show/hide properties related to MACDFastSmoothingEnabled
            PropertyDescriptor macdFastSmoothingMethodPropertyDesc = propertyDescriptorCollection["MACDFastSmoothingMethod"];
            PropertyDescriptor macdFastSmoothingPeriodPropertyDesc = propertyDescriptorCollection["MACDFastSmoothingPeriod"];
            propertyDescriptorCollection.Remove(macdFastSmoothingMethodPropertyDesc);
            propertyDescriptorCollection.Remove(macdFastSmoothingPeriodPropertyDesc);
            if (indicator.MACDFastSmoothingEnabled)
            {
                propertyDescriptorCollection.Add(macdFastSmoothingMethodPropertyDesc);
                propertyDescriptorCollection.Add(macdFastSmoothingPeriodPropertyDesc);
            }

            // Show/hide properties related to MACDSlowSmoothingEnabled
            PropertyDescriptor macdSlowSmoothingMethodPropertyDesc = propertyDescriptorCollection["MACDSlowSmoothingMethod"];
            PropertyDescriptor macdSlowSmoothingPeriodPropertyDesc = propertyDescriptorCollection["MACDSlowSmoothingPeriod"];
            propertyDescriptorCollection.Remove(macdSlowSmoothingMethodPropertyDesc);
            propertyDescriptorCollection.Remove(macdSlowSmoothingPeriodPropertyDesc);
            if (indicator.MACDSlowSmoothingEnabled)
            {
                propertyDescriptorCollection.Add(macdSlowSmoothingMethodPropertyDesc);
                propertyDescriptorCollection.Add(macdSlowSmoothingPeriodPropertyDesc);
            }

            // Show/hide properties related to BollingerStdDevSmoothingEnabled
            PropertyDescriptor bollingerStdDevSmoothingMethodPropertyDesc = propertyDescriptorCollection["BollingerStdDevSmoothingMethod"];
            PropertyDescriptor bollingerStdDevSmoothingPeriodPropertyDesc = propertyDescriptorCollection["BollingerStdDevSmoothingPeriod"];
            propertyDescriptorCollection.Remove(bollingerStdDevSmoothingMethodPropertyDesc);
            propertyDescriptorCollection.Remove(bollingerStdDevSmoothingPeriodPropertyDesc);
            if (indicator.BollingerStdDevSmoothingEnabled)
            {
                propertyDescriptorCollection.Add(bollingerStdDevSmoothingMethodPropertyDesc);
                propertyDescriptorCollection.Add(bollingerStdDevSmoothingPeriodPropertyDesc);
            }

            // Show/hide properties related to PlotMACDDiffBullishEnabled
            PropertyDescriptor plotMACDDiffBullishLowBrushPropertyDesc = propertyDescriptorCollection["PlotMACDDiffBullishLowBrush"];
            PropertyDescriptor plotMACDDiffBullishHighRiseBrushPropertyDesc = propertyDescriptorCollection["PlotMACDDiffBullishHighRiseBrush"];
            PropertyDescriptor plotMACDDiffBullishHighFallBrushPropertyDesc = propertyDescriptorCollection["PlotMACDDiffBullishHighFallBrush"];
            propertyDescriptorCollection.Remove(plotMACDDiffBullishLowBrushPropertyDesc);
            propertyDescriptorCollection.Remove(plotMACDDiffBullishHighRiseBrushPropertyDesc);
            propertyDescriptorCollection.Remove(plotMACDDiffBullishHighFallBrushPropertyDesc);
            if (indicator.PlotMACDDiffBullishEnabled)
            {
                propertyDescriptorCollection.Add(plotMACDDiffBullishLowBrushPropertyDesc);
                propertyDescriptorCollection.Add(plotMACDDiffBullishHighRiseBrushPropertyDesc);
                propertyDescriptorCollection.Add(plotMACDDiffBullishHighFallBrushPropertyDesc);
            }

            // Show/hide properties related to PlotMACDDiffBearishEnabled
            PropertyDescriptor plotMACDDiffBearishLowBrushPropertyDesc = propertyDescriptorCollection["PlotMACDDiffBearishLowBrush"];
            PropertyDescriptor plotMACDDiffBearishHighRiseBrushPropertyDesc = propertyDescriptorCollection["PlotMACDDiffBearishHighRiseBrush"];
            PropertyDescriptor plotMACDDiffBearishHighFallBrushPropertyDesc = propertyDescriptorCollection["PlotMACDDiffBearishHighFallBrush"];
            propertyDescriptorCollection.Remove(plotMACDDiffBearishLowBrushPropertyDesc);
            propertyDescriptorCollection.Remove(plotMACDDiffBearishHighRiseBrushPropertyDesc);
            propertyDescriptorCollection.Remove(plotMACDDiffBearishHighFallBrushPropertyDesc);
            if (indicator.PlotMACDDiffBearishEnabled)
            {
                propertyDescriptorCollection.Add(plotMACDDiffBearishLowBrushPropertyDesc);
                propertyDescriptorCollection.Add(plotMACDDiffBearishHighRiseBrushPropertyDesc);
                propertyDescriptorCollection.Add(plotMACDDiffBearishHighFallBrushPropertyDesc);
            }

            // Show/hide properties related to PlotExplosionEnabled
            PropertyDescriptor plotExplosionRiseBrushPropertyDesc = propertyDescriptorCollection["PlotExplosionRiseBrush"];
            PropertyDescriptor plotExplosionFallBrushPropertyDesc = propertyDescriptorCollection["PlotExplosionFallBrush"];
            propertyDescriptorCollection.Remove(plotExplosionRiseBrushPropertyDesc);
            propertyDescriptorCollection.Remove(plotExplosionFallBrushPropertyDesc);
            if (indicator.PlotExplosionEnabled)
            {
                propertyDescriptorCollection.Add(plotExplosionRiseBrushPropertyDesc);
                propertyDescriptorCollection.Add(plotExplosionFallBrushPropertyDesc);
            }

            // Show/hide properties related to BackgroundEnabled
            PropertyDescriptor backgroundUptrendBrushPropertyDesc = propertyDescriptorCollection["BackgroundUptrendBrush"];
            PropertyDescriptor backgroundDowntrendBrushPropertyDesc = propertyDescriptorCollection["BackgroundDowntrendBrush"];
            PropertyDescriptor backgroundOpacityPropertyDesc = propertyDescriptorCollection["BackgroundOpacity"];
            propertyDescriptorCollection.Remove(backgroundUptrendBrushPropertyDesc);
            propertyDescriptorCollection.Remove(backgroundDowntrendBrushPropertyDesc);
            propertyDescriptorCollection.Remove(backgroundOpacityPropertyDesc);
            if (indicator.BackgroundEnabled)
            {
                propertyDescriptorCollection.Add(backgroundUptrendBrushPropertyDesc);
                propertyDescriptorCollection.Add(backgroundDowntrendBrushPropertyDesc);
                propertyDescriptorCollection.Add(backgroundOpacityPropertyDesc);
            }

            return propertyDescriptorCollection;
        }

        // Important: This must return true otherwise the type convetor will not be called
        public override bool GetPropertiesSupported(ITypeDescriptorContext context)
        { return true; }
    }
}

#region NinjaScript generated code. Neither change nor remove.

namespace NinjaTrader.NinjaScript.Indicators
{
	public partial class Indicator : NinjaTrader.Gui.NinjaScript.IndicatorRenderBase
	{
		private LunarTick.WaddahAttarExplosion[] cacheWaddahAttarExplosion;
		public LunarTick.WaddahAttarExplosion WaddahAttarExplosion()
		{
			return WaddahAttarExplosion(Input);
		}

		public LunarTick.WaddahAttarExplosion WaddahAttarExplosion(ISeries<double> input)
		{
			if (cacheWaddahAttarExplosion != null)
				for (int idx = 0; idx < cacheWaddahAttarExplosion.Length; idx++)
					if (cacheWaddahAttarExplosion[idx] != null &&  cacheWaddahAttarExplosion[idx].EqualsInput(input))
						return cacheWaddahAttarExplosion[idx];
			return CacheIndicator<LunarTick.WaddahAttarExplosion>(new LunarTick.WaddahAttarExplosion(), input, ref cacheWaddahAttarExplosion);
		}
	}
}

namespace NinjaTrader.NinjaScript.MarketAnalyzerColumns
{
	public partial class MarketAnalyzerColumn : MarketAnalyzerColumnBase
	{
		public Indicators.LunarTick.WaddahAttarExplosion WaddahAttarExplosion()
		{
			return indicator.WaddahAttarExplosion(Input);
		}

		public Indicators.LunarTick.WaddahAttarExplosion WaddahAttarExplosion(ISeries<double> input )
		{
			return indicator.WaddahAttarExplosion(input);
		}
	}
}

namespace NinjaTrader.NinjaScript.Strategies
{
	public partial class Strategy : NinjaTrader.Gui.NinjaScript.StrategyRenderBase
	{
		public Indicators.LunarTick.WaddahAttarExplosion WaddahAttarExplosion()
		{
			return indicator.WaddahAttarExplosion(Input);
		}

		public Indicators.LunarTick.WaddahAttarExplosion WaddahAttarExplosion(ISeries<double> input )
		{
			return indicator.WaddahAttarExplosion(input);
		}
	}
}

#endregion
