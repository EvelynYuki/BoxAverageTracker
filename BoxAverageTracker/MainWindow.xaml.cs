using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;

namespace BoxAverageTracker
{
    public partial class MainWindow : Window
    {
        public static DependencyProperty BoxHitsCountProperty = DependencyProperty.Register("BoxHitsCount", typeof(int), typeof(MainWindow), new PropertyMetadata(0));
        public static DependencyProperty CurrentBoxHitsCountProperty = DependencyProperty.Register("CurrentBoxHitsCount", typeof(int), typeof(MainWindow), new PropertyMetadata(0));
        public static DependencyProperty LastBoxHitsCountProperty = DependencyProperty.Register("LastBoxHitsCount", typeof(int), typeof(MainWindow), new PropertyMetadata(0));
        public static DependencyProperty ShowCurrentBoxHitsProperty = DependencyProperty.Register("ShowCurrentBoxHits", typeof(bool), typeof(MainWindow), new PropertyMetadata(false, SaveApplicationConfig));
        public static DependencyProperty CurrentTradeHitsCountProperty = DependencyProperty.Register("CurrentTradeHitsCount", typeof(int), typeof(MainWindow), new PropertyMetadata(0));
        public static DependencyProperty LastTradeHitsCountProperty = DependencyProperty.Register("LastTradeHitsCount", typeof(int), typeof(MainWindow), new PropertyMetadata(0));
        public static DependencyProperty ShowCurrentTradeHitsProperty = DependencyProperty.Register("ShowCurrentTradeHits", typeof(bool), typeof(MainWindow), new PropertyMetadata(true, SaveApplicationConfig));

        public static DependencyProperty WeaponAveragesProperty = DependencyProperty.Register("WeaponAverages", typeof(ObservableCollection<KeyValuePair<string, float>>), typeof(MainWindow), new PropertyMetadata(new ObservableCollection<KeyValuePair<string, float>>()));
        public static DependencyProperty SelectedMapProperty = DependencyProperty.Register("SelectedMap", typeof(string), typeof(MainWindow), new PropertyMetadata(""));
        public static DependencyProperty TotalHeightProperty = DependencyProperty.Register("TotalHeight", typeof(int), typeof(MainWindow), new PropertyMetadata(100, SaveApplicationConfig));
        public static DependencyProperty TotalWidthProperty = DependencyProperty.Register("TotalWidth", typeof(int), typeof(MainWindow), new PropertyMetadata(275, SaveApplicationConfig));
        public static DependencyProperty AutoDisplayProperty = DependencyProperty.Register("AutoDisplay", typeof(bool), typeof(MainWindow), new PropertyMetadata(true, SaveApplicationConfig));
        public static DependencyProperty GameConnectedStringProperty = DependencyProperty.Register("GameConnectedString", typeof(string), typeof(MainWindow), new PropertyMetadata("Game not connected"));

        public static DependencyProperty TextFontFamilyProperty = DependencyProperty.Register("TextFontFamily", typeof(System.Windows.Media.FontFamily), typeof(MainWindow), new PropertyMetadata(new System.Windows.Media.FontFamily(), SaveApplicationConfig));
        public static DependencyProperty TextForegroundProperty = DependencyProperty.Register("TextForeground", typeof(System.Windows.Media.Brush), typeof(MainWindow), new PropertyMetadata(System.Windows.Media.Brushes.White, SaveApplicationConfig));
        public static DependencyProperty TextSizeProperty = DependencyProperty.Register("TextSize", typeof(float), typeof(MainWindow), new PropertyMetadata(30f, SaveApplicationConfig));
        public static DependencyProperty TextFontWeightProperty = DependencyProperty.Register("TextFontWeight", typeof(FontWeight), typeof(MainWindow), new PropertyMetadata(FontWeights.Normal, SaveApplicationConfig));
        public static DependencyProperty TextFontStyleProperty = DependencyProperty.Register("TextFontStyle", typeof(FontStyle), typeof(MainWindow), new PropertyMetadata(FontStyles.Normal, SaveApplicationConfig));

        public static DependencyProperty AverageTextFontFamilyProperty = DependencyProperty.Register("AverageTextFontFamily", typeof(System.Windows.Media.FontFamily), typeof(MainWindow), new PropertyMetadata(new System.Windows.Media.FontFamily(), SaveApplicationConfig));
        public static DependencyProperty AverageTextForegroundProperty = DependencyProperty.Register("AverageTextForeground", typeof(System.Windows.Media.Brush), typeof(MainWindow), new PropertyMetadata(System.Windows.Media.Brushes.White, SaveApplicationConfig));
        public static DependencyProperty AverageTextSizeProperty = DependencyProperty.Register("AverageTextSize", typeof(float), typeof(MainWindow), new PropertyMetadata(12.5f, SaveApplicationConfig));
        public static DependencyProperty AverageTextFontWeightProperty = DependencyProperty.Register("AverageTextFontWeight", typeof(FontWeight), typeof(MainWindow), new PropertyMetadata(FontWeights.Normal, SaveApplicationConfig));
        public static DependencyProperty AverageTextFontStyleProperty = DependencyProperty.Register("AverageTextFontStyle", typeof(FontStyle), typeof(MainWindow), new PropertyMetadata(FontStyles.Normal, SaveApplicationConfig));

        public static DependencyProperty SetupFinishedProperty = DependencyProperty.Register("SetupFinished", typeof(bool), typeof(MainWindow), new PropertyMetadata(false));

        private CountWeapons countWeaponsWindow = null;
        private TradeWeapons tradeWeaponsWindow = null;

        public int BoxHitsCount
        {
            get => (int)GetValue(BoxHitsCountProperty);
            set => SetValue(BoxHitsCountProperty, value);
        }

        public int CurrentBoxHitsCount
        {
            get => (int)GetValue(CurrentBoxHitsCountProperty);
            set => SetValue(CurrentBoxHitsCountProperty, value);
        }

        public int LastBoxHitsCount
        {
            get => (int)GetValue(LastBoxHitsCountProperty);
            set => SetValue(LastBoxHitsCountProperty, value);
        }

        public int CurrentTradeHitsCount
        {
            get => (int)GetValue(CurrentTradeHitsCountProperty);
            set => SetValue(CurrentTradeHitsCountProperty, value);
        }

        public int LastTradeHitsCount
        {
            get => (int)GetValue(LastTradeHitsCountProperty);
            set => SetValue(LastTradeHitsCountProperty, value);
        }

        public bool ShowCurrentBoxHits
        {
            get => Dispatcher.Invoke(() => (bool)GetValue(ShowCurrentBoxHitsProperty));
            set => Dispatcher.Invoke(() => SetValue(ShowCurrentBoxHitsProperty, value));
        }

        public bool ShowCurrentTradeHits
        {
            get => Dispatcher.Invoke(() => (bool)GetValue(ShowCurrentTradeHitsProperty));
            set => Dispatcher.Invoke(() => SetValue(ShowCurrentTradeHitsProperty, value));
        }

        public ObservableCollection<KeyValuePair<string, float>> WeaponAverages
        {
            get => Dispatcher.Invoke(() => (ObservableCollection<KeyValuePair<string, float>>)GetValue(WeaponAveragesProperty));
            set => Dispatcher.Invoke(() => SetValue(WeaponAveragesProperty, value));
        }

        public string SelectedMap
        {
            get => Dispatcher.Invoke(() => (string)GetValue(SelectedMapProperty));
            set => Dispatcher.Invoke(() => SetValue(SelectedMapProperty, value));
        }

        public System.Windows.Media.FontFamily TextFontFamily
        {
            get => (System.Windows.Media.FontFamily)GetValue(TextFontFamilyProperty);
            set => SetValue(TextFontFamilyProperty, value);
        }

        public System.Windows.Media.Brush TextForeground
        {
            get => (System.Windows.Media.Brush)GetValue(TextForegroundProperty);
            set => SetValue(TextForegroundProperty, value);
        }

        public FontWeight TextFontWeight
        {
            get => (FontWeight)GetValue(TextFontWeightProperty);
            set => SetValue(TextFontWeightProperty, value);
        }

        public FontStyle TextFontStyle
        {
            get => (FontStyle)GetValue(TextFontStyleProperty);
            set => SetValue(TextFontStyleProperty, value);
        }

        public float TextSize
        {
            get => (float)GetValue(TextSizeProperty);
            set => SetValue(TextSizeProperty, value);
        }

        public bool AutoDisplay
        {
            get => Dispatcher.Invoke(() => (bool)GetValue(AutoDisplayProperty));
            set => Dispatcher.Invoke(() => SetValue(AutoDisplayProperty, value));
        }

        public System.Windows.Media.FontFamily AverageTextFontFamily
        {
            get => (System.Windows.Media.FontFamily)GetValue(AverageTextFontFamilyProperty);
            set => SetValue(AverageTextFontFamilyProperty, value);
        }

        public System.Windows.Media.Brush AverageTextForeground
        {
            get => (System.Windows.Media.Brush)GetValue(AverageTextForegroundProperty);
            set => SetValue(AverageTextForegroundProperty, value);
        }

        public float AverageTextSize
        {
            get => (float)GetValue(AverageTextSizeProperty);
            set => SetValue(AverageTextSizeProperty, value);
        }

        public FontWeight AverageTextFontWeight
        {
            get => (FontWeight)GetValue(AverageTextFontWeightProperty);
            set => SetValue(AverageTextFontWeightProperty, value);
        }

        public FontStyle AverageTextFontStyle
        {
            get => (FontStyle)GetValue(AverageTextFontStyleProperty);
            set => SetValue(AverageTextFontStyleProperty, value);
        }

        public int TotalHeight
        {
            get => (int)GetValue(TotalHeightProperty);
            set => SetValue(TotalHeightProperty, value);
        }

        public int TotalWidth
        {
            get => (int)GetValue(TotalWidthProperty);
            set => SetValue(TotalWidthProperty, value);
        }

        public string GameConnectedString
        {
            get => Dispatcher.Invoke(() => (string)GetValue(GameConnectedStringProperty));
            set => Dispatcher.Invoke(() => SetValue(GameConnectedStringProperty, value));
        }

        public bool SetupFinished
        {
            get => Dispatcher.Invoke(() => (bool)GetValue(SetupFinishedProperty));
            set => Dispatcher.Invoke(() => SetValue(SetupFinishedProperty, value));
        }

        private Dictionary<string, List<int>> m_WeaponsGotten = new Dictionary<string, List<int>>();
        private Dictionary<string, int> m_WeaponsBoxHits = new Dictionary<string, int>();
        private List<string> m_WeaponsToDisplay = new List<string>();
        private List<string> m_WeaponsToNotCount = new List<string>();
        private List<string> m_WeaponsBeingTraded = new List<string>();

        private List<int> m_WhiteInventory = new List<int>();
        private List<int> m_BlueInventory = new List<int>();
        private List<int> m_YellowInventory = new List<int>();
        private List<int> m_GreenInventory = new List<int>();

        private List<int> m_WhiteAmmos = new List<int>();
        private List<int> m_BlueAmmos = new List<int>();
        private List<int> m_YellowAmmos = new List<int>();
        private List<int> m_GreenAmmos = new List<int>();

        private List<int> m_WhiteTmpInventory = new List<int>();
        private List<int> m_BlueTmpInventory = new List<int>();
        private List<int> m_YellowTmpInventory = new List<int>();
        private List<int> m_GreenTmpInventory = new List<int>();

        private static readonly HashSet<string> s_SpecialWeapons = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Thundergun", "Matrioshka", "Crossbow", "Ballistic Knife", "Scavenger", "VR-11",
            "Wunderwaffe DG-2", "Winter's howl", "Wavegun", "31-79 Jgb 215"
        };

        private static readonly string[] s_AllWeaponNames = new[]
        {
            "Python", "CZ75", "G11", "FAMAS", "Spectre", "CZ75x2", "SPAS-12", "HS-10", "AUG", "Galil", "Commando",
            "FN FAL", "Dragunov", "L96A1", "RPK", "HK21", "M72 LAW", "China Lake", "Gersh", "Matrioshka", "Ray Gun",
            "Thundergun", "Crossbow", "Ballistic Knife", "Scavenger", "VR-11", "Wunderwaffe DG-2", "Winter's howl",
            "QED", "Wavegun", "31-79 Jgb 215", "Teddy bear"
        };

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            m_WeaponsBoxHits = s_AllWeaponNames.ToDictionary(n => n, n => 0);
            m_WeaponsGotten = s_AllWeaponNames.ToDictionary(n => n, n => new List<int>());

            Loaded += MainWindow_Loaded;
            Closed += MainWindow_Closed;
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            if (PresentationSource.FromVisual(this) is HwndSource hwndSource)
                hwndSource.CompositionTarget.RenderMode = RenderMode.SoftwareOnly;

            base.OnSourceInitialized(e);
        }

        private void MainWindow_Closed(object sender, EventArgs e)
        {
            if (BoxHitsCount > 0 && SetupFinished)
            {
                System.Windows.Forms.DialogResult dialogResult = System.Windows.Forms.MessageBox.Show(
                    "You're closing the box hits tracker but it has registered box hits.\nDo you want to save the stats and the game before closing it ?",
                    "Save & Exit", System.Windows.Forms.MessageBoxButtons.YesNo, System.Windows.Forms.MessageBoxIcon.Question);

                if (dialogResult == System.Windows.Forms.DialogResult.Yes)
                {
                    SaveGame();
                    ExportGame();
                }
            }

            BlackOpsLibrary.m_ProcessHandle = null;
            BlackOpsLibrary.m_BlackOpsProcess = null;
            GameConnectedString = "Game not connected";

            Application.Current?.Shutdown();
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            ListMaps.ContextMenu = ContextMenu = (ContextMenu)Resources["MainMenu"];
            LoadApplicationConfig();

            await UpdateTracking();
        }

        private async Task UpdateTracking()
        {
            await Task.Run(() =>
            {
                while (true)
                {
                    if (!BlackOpsLibrary.IsGameClosed())
                    {
                        bool isBoxRandomizing = false;
                        int timeSinceLastRandom = 0;

                        int previousTime = BlackOpsLibrary.ReadInt(T5_Constants.C_TIMEADDRESS);
                        int previousMoonTeddy = BlackOpsLibrary.ReadInt(T5_Constants.C_MOONTEDDYBEAR);

                        int whitePreviousPoints = BlackOpsLibrary.ReadInt(T5_Constants.C_WHITEPOINTSADDRESS);
                        int whitePreviousKills = BlackOpsLibrary.ReadInt(T5_Constants.C_WHITEKILLSADDRESS);
                        int whitePreviousDowns = BlackOpsLibrary.ReadInt(T5_Constants.C_WHITEDOWNSADDRESS);
                        int whitePreviousRevives = BlackOpsLibrary.ReadInt(T5_Constants.C_WHITEREVIVESADDRESS);

                        int bluePreviousPoints = BlackOpsLibrary.ReadInt(T5_Constants.C_BLUEPOINTSADDRESS);
                        int bluePreviousKills = BlackOpsLibrary.ReadInt(T5_Constants.C_BLUEKILLSADDRESS);
                        int bluePreviousDowns = BlackOpsLibrary.ReadInt(T5_Constants.C_BLUEDOWNSADDRESS);
                        int bluePreviousRevives = BlackOpsLibrary.ReadInt(T5_Constants.C_BLUEREVIVESADDRESS);

                        int yellowPreviousPoints = BlackOpsLibrary.ReadInt(T5_Constants.C_YELLOWPOINTSADDRESS);
                        int yellowPreviousKills = BlackOpsLibrary.ReadInt(T5_Constants.C_YELLOWKILLSADDRESS);
                        int yellowPreviousDowns = BlackOpsLibrary.ReadInt(T5_Constants.C_YELLOWDOWNSADDRESS);
                        int yellowPreviousRevives = BlackOpsLibrary.ReadInt(T5_Constants.C_YELLOWREVIVESADDRESS);

                        int greenPreviousPoints = BlackOpsLibrary.ReadInt(T5_Constants.C_GREENPOINTSADDRESS);
                        int greenPreviousKills = BlackOpsLibrary.ReadInt(T5_Constants.C_GREENKILLSADDRESS);
                        int greenPreviousDowns = BlackOpsLibrary.ReadInt(T5_Constants.C_GREENDOWNSADDRESS);
                        int greenPreviousRevives = BlackOpsLibrary.ReadInt(T5_Constants.C_GREENREVIVESADDRESS);

                        InitializeInventories();

                        while (BlackOpsLibrary.m_BlackOpsProcess != null && !BlackOpsLibrary.m_BlackOpsProcess.HasExited)
                        {
                            try
                            {
                                GameConnectedString = string.Empty;

                                int timeCount = BlackOpsLibrary.ReadInt(T5_Constants.C_TIMEADDRESS);
                                int moonTeddy = BlackOpsLibrary.ReadInt(T5_Constants.C_MOONTEDDYBEAR);
                                string mapName = BlackOpsLibrary.ReadString(T5_Constants.C_MAPNAME_ADDRESS);
                                bool mustReset = timeCount < 50 || string.IsNullOrEmpty(SelectedMap);

                                if (mustReset)
                                {
                                    UpdateSelectedMap(mapName);
                                    RefreshWeaponAverages();
                                    ResetTracking();
                                }
                                else if (timeCount != previousTime && mapName != "frontend")
                                {
                                    int whitePointsCount = BlackOpsLibrary.ReadInt(T5_Constants.C_WHITEPOINTSADDRESS);
                                    int whiteKillsCount = BlackOpsLibrary.ReadInt(T5_Constants.C_WHITEKILLSADDRESS);
                                    int whiteDownsCount = BlackOpsLibrary.ReadInt(T5_Constants.C_WHITEDOWNSADDRESS);
                                    int whiteRevivesCount = BlackOpsLibrary.ReadInt(T5_Constants.C_WHITEREVIVESADDRESS);

                                    int bluePointsCount = BlackOpsLibrary.ReadInt(T5_Constants.C_BLUEPOINTSADDRESS);
                                    int blueKillsCount = BlackOpsLibrary.ReadInt(T5_Constants.C_BLUEKILLSADDRESS);
                                    int blueDownsCount = BlackOpsLibrary.ReadInt(T5_Constants.C_BLUEDOWNSADDRESS);
                                    int blueRevivesCount = BlackOpsLibrary.ReadInt(T5_Constants.C_BLUEREVIVESADDRESS);

                                    int yellowPointsCount = BlackOpsLibrary.ReadInt(T5_Constants.C_YELLOWPOINTSADDRESS);
                                    int yellowKillsCount = BlackOpsLibrary.ReadInt(T5_Constants.C_YELLOWKILLSADDRESS);
                                    int yellowDownsCount = BlackOpsLibrary.ReadInt(T5_Constants.C_YELLOWDOWNSADDRESS);
                                    int yellowRevivesCount = BlackOpsLibrary.ReadInt(T5_Constants.C_YELLOWREVIVESADDRESS);

                                    int greenPointsCount = BlackOpsLibrary.ReadInt(T5_Constants.C_GREENPOINTSADDRESS);
                                    int greenKillsCount = BlackOpsLibrary.ReadInt(T5_Constants.C_GREENKILLSADDRESS);
                                    int greenDownsCount = BlackOpsLibrary.ReadInt(T5_Constants.C_GREENDOWNSADDRESS);
                                    int greenRevivesCount = BlackOpsLibrary.ReadInt(T5_Constants.C_GREENREVIVESADDRESS);

                                    bool mustUpdate = false;

                                    bool whiteHasHit = HasHitBox(whitePreviousPoints, whitePointsCount, whitePreviousKills, whiteKillsCount, whitePreviousDowns, whiteDownsCount);
                                    bool blueHasHit = HasHitBox(bluePreviousPoints, bluePointsCount, bluePreviousKills, blueKillsCount, bluePreviousDowns, blueDownsCount);
                                    bool yellowHasHit = HasHitBox(yellowPreviousPoints, yellowPointsCount, yellowPreviousKills, yellowKillsCount, yellowPreviousDowns, yellowDownsCount);
                                    bool greenHasHit = HasHitBox(greenPreviousPoints, greenPointsCount, greenPreviousKills, greenKillsCount, greenPreviousDowns, greenDownsCount);

                                    bool inventoryHasChanged = HasWhiteInventoryChanged() || HasBlueInventoryChanged() || HasYellowInventoryChanged() || HasGreenInventoryChanged();
                                    bool ammoBought = HasWhiteBoughtAmmo() || HasBlueBoughtAmmo() || HasYellowBoughtAmmo() || HasGreenBoughtAmmo();

                                    if (ammoBought) UpdateAmmos();

                                    if (whiteHasHit || blueHasHit || yellowHasHit || greenHasHit)
                                    {
                                        if (!inventoryHasChanged && !ammoBought)
                                        {
                                            SetBoxHits(GetBoxHits() + 1);
                                            SetCurrentBoxHits(GetCurrentBoxHits() + 1);

                                            isBoxRandomizing = true;
                                            timeSinceLastRandom = 0;

                                            m_WhiteTmpInventory = new List<int>(m_WhiteInventory);
                                            m_BlueTmpInventory = new List<int>(m_BlueInventory);
                                            m_YellowTmpInventory = new List<int>(m_YellowInventory);
                                            m_GreenTmpInventory = new List<int>(m_GreenInventory);

                                            if (SetupFinished)
                                            {
                                                AddBoxHitForEachWeapon(whiteHasHit, blueHasHit, yellowHasHit, greenHasHit);

                                                if (!PlayersHaveAllTradingWeapons())
                                                {
                                                    SetCurrentTradeHits(GetCurrentTradeHits() + 1);
                                                }
                                            }
                                        }

                                        mustUpdate = true;
                                    }

                                    bool whiteGotTeddy = HasGottenTeddyBear(whitePreviousPoints, whitePointsCount, whitePreviousKills, whiteKillsCount, whitePreviousRevives, whiteRevivesCount);
                                    bool blueGotTeddy = HasGottenTeddyBear(bluePreviousPoints, bluePointsCount, bluePreviousKills, blueKillsCount, bluePreviousRevives, blueRevivesCount);
                                    bool yellowGotTeddy = HasGottenTeddyBear(yellowPreviousPoints, yellowPointsCount, yellowPreviousKills, yellowKillsCount, yellowPreviousRevives, yellowRevivesCount);
                                    bool greenGotTeddy = HasGottenTeddyBear(greenPreviousPoints, greenPointsCount, greenPreviousKills, greenKillsCount, greenPreviousRevives, greenRevivesCount);

                                    if (whiteGotTeddy || blueGotTeddy || yellowGotTeddy || greenGotTeddy)
                                    {
                                        if (!m_WeaponsToNotCount.Any(x => x == "Teddy bear"))
                                        {
                                            if (SetupFinished)
                                            {
                                                m_WeaponsGotten["Teddy bear"].Add(GetBoxHits());
                                                mustUpdate = true;
                                            }

                                            SetLastBoxHits(GetCurrentBoxHits());
                                            SetCurrentBoxHits(0);
                                        }
                                    }

                                    if (inventoryHasChanged)
                                    {
                                        if (SetupFinished)
                                        {
                                            UpdateChangedWeapon();
                                            mustUpdate = true;
                                        }
                                        UpdateInventories();
                                    }

                                    if (isBoxRandomizing && timeSinceLastRandom >= 70)
                                    {
                                        isBoxRandomizing = false;
                                        if (SetupFinished)
                                        {
                                            foreach (var diff in m_WhiteTmpInventory.Where(p => !m_WhiteInventory.Contains(p)))
                                            {
                                                AddBoxHitForSpecificWeapon(diff);
                                                mustUpdate = true;
                                            }

                                            foreach (var diff in m_BlueTmpInventory.Where(p => !m_BlueInventory.Contains(p)))
                                            {
                                                AddBoxHitForSpecificWeapon(diff);
                                                mustUpdate = true;
                                            }

                                            foreach (var diff in m_YellowTmpInventory.Where(p => !m_YellowInventory.Contains(p)))
                                            {
                                                AddBoxHitForSpecificWeapon(diff);
                                                mustUpdate = true;
                                            }

                                            foreach (var diff in m_GreenTmpInventory.Where(p => !m_GreenInventory.Contains(p)))
                                            {
                                                AddBoxHitForSpecificWeapon(diff);
                                                mustUpdate = true;
                                            }
                                        }

                                        WeaponAverages = new ObservableCollection<KeyValuePair<string, float>>(WeaponAverages.ToList());
                                    }

                                    if (mustUpdate)
                                    {
                                        RefreshWeaponAverages();
                                    }

                                    previousTime = timeCount;

                                    whitePreviousPoints = whitePointsCount;
                                    whitePreviousKills = whiteKillsCount;
                                    whitePreviousDowns = whiteDownsCount;
                                    whitePreviousRevives = whiteRevivesCount;

                                    bluePreviousPoints = bluePointsCount;
                                    bluePreviousKills = blueKillsCount;
                                    bluePreviousDowns = blueDownsCount;
                                    bluePreviousRevives = blueRevivesCount;

                                    yellowPreviousPoints = yellowPointsCount;
                                    yellowPreviousKills = yellowKillsCount;
                                    yellowPreviousDowns = yellowDownsCount;
                                    yellowPreviousRevives = yellowRevivesCount;

                                    greenPreviousPoints = greenPointsCount;
                                    greenPreviousKills = greenKillsCount;
                                    greenPreviousDowns = greenDownsCount;
                                    greenPreviousRevives = greenRevivesCount;

                                    previousMoonTeddy = moonTeddy;
                                    timeSinceLastRandom++;

                                    UpdateAmmos();
                                }

                                Thread.Sleep(50);
                            }
                            catch (Exception)
                            {
                                break;
                            }
                        }
                    }
                    else
                    {
                        BlackOpsLibrary.m_ProcessHandle = null;
                        BlackOpsLibrary.m_BlackOpsProcess = null;
                        GameConnectedString = "Game not connected";
                        Thread.Sleep(1000);
                    }
                }
            });
        }

        private void ResetTracking()
        {
            SetBoxHits(0);
            SetCurrentBoxHits(0);
            SetCurrentTradeHits(0);
            SetLastTradeHits(0);
            SetLastBoxHits(0);
            SetupFinished = false;

            var newGotten = m_WeaponsGotten.ToDictionary(kv => kv.Key, kv => new List<int>());
            m_WeaponsGotten = newGotten;

            var newHits = m_WeaponsBoxHits.ToDictionary(kv => kv.Key, kv => 0);
            m_WeaponsBoxHits = newHits;

            WeaponAverages = new ObservableCollection<KeyValuePair<string, float>>(WeaponAverages.Select(kv => new KeyValuePair<string, float>(kv.Key, 0f)));
        }

        private void UpdateSelectedMap(string mapId)
        {
            switch (mapId)
            {
                case "zombie_cod5_prototype":
                    if (SelectedMap != "Nacht Der Untoten")
                    {
                        m_WeaponsToDisplay = new List<string>();
                        SetSelectedMap("Nacht Der Untoten");
                        if (AutoDisplay) m_WeaponsToDisplay.Add("Thundergun");
                        m_WeaponsBeingTraded.Add("Thundergun");
                    }
                    break;
                case "frontend":
                    m_WeaponsToDisplay = new List<string>();
                    SetSelectedMap("MainMenu");
                    break;
                case "zombie_theater":
                    if (SelectedMap != "Kino der Toten")
                    {
                        m_WeaponsToDisplay = new List<string>();
                        SetSelectedMap("Kino der Toten");
                        if (AutoDisplay) m_WeaponsToDisplay.Add("Thundergun");
                        m_WeaponsBeingTraded.Add("Thundergun");
                    }
                    break;
                case "zombie_cod5_asylum":
                    if (SelectedMap != "Verruckt")
                    {
                        m_WeaponsToDisplay = new List<string>();
                        SetSelectedMap("Verruckt");
                        if (AutoDisplay) { m_WeaponsToDisplay.AddRange(new[] { "Ray Gun", "Winter's howl", "M72 LAW" }); }
                        m_WeaponsBeingTraded.AddRange(new[] { "Ray Gun", "Winter's howl", "M72 LAW" });
                    }
                    break;
                case "zombie_pentagon":
                    if (SelectedMap != "Five")
                    {
                        m_WeaponsToDisplay = new List<string>();
                        SetSelectedMap("Five");
                        if (AutoDisplay) { m_WeaponsToDisplay.AddRange(new[] { "Ray Gun", "Winter's howl", "M72 LAW" }); }
                        m_WeaponsBeingTraded.AddRange(new[] { "Ray Gun", "Winter's howl", "M72 LAW" });
                    }
                    break;
                case "zombie_coast":
                    if (SelectedMap != "Call of the Dead")
                    {
                        m_WeaponsToDisplay = new List<string>();
                        SetSelectedMap("Call of the Dead");
                        if (AutoDisplay) { m_WeaponsToDisplay.AddRange(new[] { "VR-11", "Scavenger", "Ray Gun", "M72 LAW", "Crossbow" }); }
                        m_WeaponsBeingTraded.AddRange(new[] { "VR-11", "Scavenger", "Ray Gun", "M72 LAW" });
                    }
                    break;
                case "zombie_cod5_factory":
                    if (SelectedMap != "Der Riese")
                    {
                        SetSelectedMap("Der Riese");
                        if (AutoDisplay) m_WeaponsToDisplay.Add("Wunderwaffe DG-2");
                        m_WeaponsBeingTraded.Add("Wunderwaffe DG-2");
                    }
                    break;
                case "zombie_cod5_sumpf":
                    if (SelectedMap != "Shi No Numa")
                    {
                        m_WeaponsToDisplay = new List<string>();
                        SetSelectedMap("Shi No Numa");
                        if (AutoDisplay) m_WeaponsToDisplay.Add("Wunderwaffe DG-2");
                        m_WeaponsBeingTraded.Add("Wunderwaffe DG-2");
                    }
                    break;
                case "zombie_temple":
                    if (SelectedMap != "Shangri-la")
                    {
                        m_WeaponsToDisplay = new List<string>();
                        SetSelectedMap("Shangri-la");
                        if (AutoDisplay) m_WeaponsToDisplay.Add("31-79 Jgb 215");
                        m_WeaponsBeingTraded.Add("31-79 Jgb 215");
                    }
                    break;
                case "zombie_moon":
                    if (SelectedMap != "Moon")
                    {
                        m_WeaponsToDisplay = new List<string>();
                        SetSelectedMap("Moon");
                        if (AutoDisplay) m_WeaponsToDisplay.AddRange(new[] { "Wavegun", "Gersh", "QED" });
                        m_WeaponsBeingTraded.AddRange(new[] { "Gersh", "QED" });
                    }
                    break;
                case "zombie_cosmodrome":
                    if (SelectedMap != "Ascension")
                    {
                        m_WeaponsToDisplay = new List<string>();
                        SetSelectedMap("Ascension");
                        if (AutoDisplay) m_WeaponsToDisplay.AddRange(new[] { "Thundergun", "Gersh" });
                        m_WeaponsBeingTraded.Add("Thundergun");
                    }
                    break;
                default:
                    break;
            }
        }

        private void InitializeInventories()
        {
            m_WhiteInventory = ReadInts(
                T5_Constants.C_WHITEWEAPONSLOT1, T5_Constants.C_WHITEWEAPONSLOT2, T5_Constants.C_WHITEWEAPONSLOT3,
                T5_Constants.C_WHITEWEAPONSLOT4, T5_Constants.C_WHITEWEAPONSLOT5, T5_Constants.C_WHITEWEAPONSLOT6,
                T5_Constants.C_WHITEWEAPONSLOT7, T5_Constants.C_WHITEWEAPONSLOT8, T5_Constants.C_WHITEWEAPONSLOT9);

            m_BlueInventory = ReadInts(
                T5_Constants.C_BLUEWEAPONSLOT1, T5_Constants.C_BLUEWEAPONSLOT2, T5_Constants.C_BLUEWEAPONSLOT3,
                T5_Constants.C_BLUEWEAPONSLOT4, T5_Constants.C_BLUEWEAPONSLOT5, T5_Constants.C_BLUEWEAPONSLOT6,
                T5_Constants.C_BLUEWEAPONSLOT7, T5_Constants.C_BLUEWEAPONSLOT8, T5_Constants.C_BLUEWEAPONSLOT9);

            m_YellowInventory = ReadInts(
                T5_Constants.C_YELLOWWEAPONSLOT1, T5_Constants.C_YELLOWWEAPONSLOT2, T5_Constants.C_YELLOWWEAPONSLOT3,
                T5_Constants.C_YELLOWWEAPONSLOT4, T5_Constants.C_YELLOWWEAPONSLOT5, T5_Constants.C_YELLOWWEAPONSLOT6,
                T5_Constants.C_YELLOWWEAPONSLOT7, T5_Constants.C_YELLOWWEAPONSLOT8, T5_Constants.C_YELLOWWEAPONSLOT9);

            m_GreenInventory = ReadInts(
                T5_Constants.C_GREENWEAPONSLOT1, T5_Constants.C_GREENWEAPONSLOT2, T5_Constants.C_GREENWEAPONSLOT3,
                T5_Constants.C_GREENWEAPONSLOT4, T5_Constants.C_GREENWEAPONSLOT5, T5_Constants.C_GREENWEAPONSLOT6,
                T5_Constants.C_GREENWEAPONSLOT7, T5_Constants.C_GREENWEAPONSLOT8, T5_Constants.C_GREENWEAPONSLOT9);

            m_WhiteAmmos = ReadInts(
                T5_Constants.C_WHITEAMMOSSLOT1, T5_Constants.C_WHITEAMMOSSLOT2, T5_Constants.C_WHITEAMMOSSLOT3,
                T5_Constants.C_WHITEAMMOSSLOT1_2, T5_Constants.C_WHITEAMMOSSLOT2_2, T5_Constants.C_WHITEAMMOSSLOT3_2);

            m_BlueAmmos = ReadInts(
                T5_Constants.C_BLUEAMMOSSLOT1, T5_Constants.C_BLUEAMMOSSLOT2, T5_Constants.C_BLUEAMMOSSLOT3,
                T5_Constants.C_BLUEAMMOSSLOT1_2, T5_Constants.C_BLUEAMMOSSLOT2_2, T5_Constants.C_BLUEAMMOSSLOT3_2);

            m_YellowAmmos = ReadInts(
                T5_Constants.C_YELLOWAMMOSSLOT1, T5_Constants.C_YELLOWAMMOSSLOT2, T5_Constants.C_YELLOWAMMOSSLOT3,
                T5_Constants.C_YELLOWAMMOSSLOT1_2, T5_Constants.C_YELLOWAMMOSSLOT2_2, T5_Constants.C_YELLOWAMMOSSLOT3_2);

            m_GreenAmmos = ReadInts(
                T5_Constants.C_GREENAMMOSSLOT1, T5_Constants.C_GREENAMMOSSLOT2, T5_Constants.C_GREENAMMOSSLOT3,
                T5_Constants.C_GREENAMMOSSLOT1_2, T5_Constants.C_GREENAMMOSSLOT2_2, T5_Constants.C_GREENAMMOSSLOT3_2);
        }

        private List<int> ReadInts(params int[] addresses)
        {
            var list = new List<int>(addresses.Length);
            foreach (var addr in addresses) list.Add(BlackOpsLibrary.ReadInt(addr));
            return list;
        }

        private void AddBoxHitForSpecificWeapon(int weaponKey)
        {
            var dict = GetWeaponsDictionary();
            if (dict == null) return;
            if (dict.TryGetValue(weaponKey, out var weapon) && !m_WeaponsToNotCount.Any(x => x == weapon))
            {
                m_WeaponsBoxHits[weapon]++;
            }
        }

        private static void SaveApplicationConfig(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            MainWindow mainWindow = (MainWindow)d;
            mainWindow.SaveApplicationConfig();
        }

        private bool HasHitBox(int previousPoints, int pointsCount, int previousKills, int killsCount, int previousDowns, int downsCount)
        {
            return previousDowns == downsCount &&
                   ((previousPoints - pointsCount >= 920 && previousPoints - pointsCount <= 950) ||
                    (previousPoints - pointsCount >= 880 && previousPoints - pointsCount <= 900 && killsCount - previousKills == 1) ||
                    (previousPoints - pointsCount == 10) ||
                    (SelectedMap == "Moon" && (previousPoints - pointsCount == 600 || previousPoints - pointsCount == 1200)));
        }

        private bool HasGottenTeddyBear(int previousPoints, int pointsCount, int previousKills, int killsCount, int previousRevives, int revivesCount)
        {
            return previousPoints - pointsCount == -950 && killsCount - previousKills == 0 && SelectedMap != "Moon" && previousRevives == revivesCount;
        }

        private void AddBoxHitForEachWeapon(bool whiteHasHit, bool blueHasHit, bool yellowHasHit, bool greenHasHit)
        {
            var dict = GetWeaponsDictionary();
            if (dict == null) return;
            ManageMapAverages(dict, whiteHasHit, blueHasHit, yellowHasHit, greenHasHit);
        }

        private void ManageMapAverages(Dictionary<int, string> weaponsDictionary, bool whiteHasHit, bool blueHasHit, bool yellowHasHit, bool greenHasHit)
        {
            var alreadyCheckedWeapons = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var kv in weaponsDictionary)
            {
                string weaponName = kv.Value;
                if (alreadyCheckedWeapons.Contains(weaponName)) continue;
                alreadyCheckedWeapons.Add(weaponName);

                bool inAnyInventory = m_WhiteInventory.Any(x => weaponsDictionary.ContainsKey(x) && weaponsDictionary[x] == weaponName)
                                   || m_BlueInventory.Any(x => weaponsDictionary.ContainsKey(x) && weaponsDictionary[x] == weaponName)
                                   || m_YellowInventory.Any(x => weaponsDictionary.ContainsKey(x) && weaponsDictionary[x] == weaponName)
                                   || m_GreenInventory.Any(x => weaponsDictionary.ContainsKey(x) && weaponsDictionary[x] == weaponName);

                bool isSpecial = s_SpecialWeapons.Contains(weaponsDictionary[kv.Key]);

                if (!inAnyInventory && isSpecial)
                {
                    if (!m_WeaponsToNotCount.Any(x => x == weaponName)) m_WeaponsBoxHits[weaponName]++;
                    continue;
                }

                if (!m_WhiteInventory.Any(x => weaponsDictionary.ContainsKey(x) && weaponsDictionary[x] == weaponName) && whiteHasHit && !isSpecial)
                {
                    if (!m_WeaponsToNotCount.Any(x => x == weaponName)) m_WeaponsBoxHits[weaponName]++;
                    continue;
                }

                if (!m_BlueInventory.Any(x => weaponsDictionary.ContainsKey(x) && weaponsDictionary[x] == weaponName) && blueHasHit && !isSpecial)
                {
                    if (!m_WeaponsToNotCount.Any(x => x == weaponName)) m_WeaponsBoxHits[weaponName]++;
                    continue;
                }

                if (!m_YellowInventory.Any(x => weaponsDictionary.ContainsKey(x) && weaponsDictionary[x] == weaponName) && yellowHasHit && !isSpecial)
                {
                    if (!m_WeaponsToNotCount.Any(x => x == weaponName)) m_WeaponsBoxHits[weaponName]++;
                    continue;
                }

                if (!m_GreenInventory.Any(x => weaponsDictionary.ContainsKey(x) && weaponsDictionary[x] == weaponName) && greenHasHit && !isSpecial)
                {
                    if (!m_WeaponsToNotCount.Any(x => x == weaponName)) m_WeaponsBoxHits[weaponName]++;
                }
            }

            if (SelectedMap != "Nacht Der Untoten" && SelectedMap != "Moon" && SelectedMap != "MainMenu")
            {
                if (!m_WeaponsToNotCount.Any(x => x == "Teddy bear"))
                {
                    m_WeaponsBoxHits["Teddy bear"]++;
                }
            }
        }

        private bool HasInventoryChanged(List<int> inventory, params int[] addresses)
        {
            for (int i = 0; i < addresses.Length; i++)
            {
                if (inventory[i] != BlackOpsLibrary.ReadInt(addresses[i])) return true;
            }
            return false;
        }

        private bool HasWhiteInventoryChanged() => HasInventoryChanged(m_WhiteInventory,
            T5_Constants.C_WHITEWEAPONSLOT1, T5_Constants.C_WHITEWEAPONSLOT2, T5_Constants.C_WHITEWEAPONSLOT3,
            T5_Constants.C_WHITEWEAPONSLOT4, T5_Constants.C_WHITEWEAPONSLOT5, T5_Constants.C_WHITEWEAPONSLOT6,
            T5_Constants.C_WHITEWEAPONSLOT7, T5_Constants.C_WHITEWEAPONSLOT8, T5_Constants.C_WHITEWEAPONSLOT9);

        private bool HasBlueInventoryChanged() => HasInventoryChanged(m_BlueInventory,
            T5_Constants.C_BLUEWEAPONSLOT1, T5_Constants.C_BLUEWEAPONSLOT2, T5_Constants.C_BLUEWEAPONSLOT3,
            T5_Constants.C_BLUEWEAPONSLOT4, T5_Constants.C_BLUEWEAPONSLOT5, T5_Constants.C_BLUEWEAPONSLOT6,
            T5_Constants.C_BLUEWEAPONSLOT7, T5_Constants.C_BLUEWEAPONSLOT8, T5_Constants.C_BLUEWEAPONSLOT9);

        private bool HasYellowInventoryChanged() => HasInventoryChanged(m_YellowInventory,
            T5_Constants.C_YELLOWWEAPONSLOT1, T5_Constants.C_YELLOWWEAPONSLOT2, T5_Constants.C_YELLOWWEAPONSLOT3,
            T5_Constants.C_YELLOWWEAPONSLOT4, T5_Constants.C_YELLOWWEAPONSLOT5, T5_Constants.C_YELLOWWEAPONSLOT6,
            T5_Constants.C_YELLOWWEAPONSLOT7, T5_Constants.C_YELLOWWEAPONSLOT8, T5_Constants.C_YELLOWWEAPONSLOT9);

        private bool HasGreenInventoryChanged() => HasInventoryChanged(m_GreenInventory,
            T5_Constants.C_GREENWEAPONSLOT1, T5_Constants.C_GREENWEAPONSLOT2, T5_Constants.C_GREENWEAPONSLOT3,
            T5_Constants.C_GREENWEAPONSLOT4, T5_Constants.C_GREENWEAPONSLOT5, T5_Constants.C_GREENWEAPONSLOT6,
            T5_Constants.C_GREENWEAPONSLOT7, T5_Constants.C_GREENWEAPONSLOT8, T5_Constants.C_GREENWEAPONSLOT9);

        private bool HasAmmoBought(List<int> ammos, params int[] addresses)
        {
            for (int i = 0; i < addresses.Length; i++)
            {
                if (ammos[i] < BlackOpsLibrary.ReadInt(addresses[i])) return true;
            }
            return false;
        }

        private bool HasWhiteBoughtAmmo() => HasAmmoBought(m_WhiteAmmos,
            T5_Constants.C_WHITEAMMOSSLOT1, T5_Constants.C_WHITEAMMOSSLOT2, T5_Constants.C_WHITEAMMOSSLOT3,
            T5_Constants.C_WHITEAMMOSSLOT1_2, T5_Constants.C_WHITEAMMOSSLOT2_2, T5_Constants.C_WHITEAMMOSSLOT3_2);

        private bool HasBlueBoughtAmmo() => HasAmmoBought(m_BlueAmmos,
            T5_Constants.C_BLUEAMMOSSLOT1, T5_Constants.C_BLUEAMMOSSLOT2, T5_Constants.C_BLUEAMMOSSLOT3,
            T5_Constants.C_BLUEAMMOSSLOT1_2, T5_Constants.C_BLUEAMMOSSLOT2_2, T5_Constants.C_BLUEAMMOSSLOT3_2);

        private bool HasYellowBoughtAmmo() => HasAmmoBought(m_YellowAmmos,
            T5_Constants.C_YELLOWAMMOSSLOT1, T5_Constants.C_YELLOWAMMOSSLOT2, T5_Constants.C_YELLOWAMMOSSLOT3,
            T5_Constants.C_YELLOWAMMOSSLOT1_2, T5_Constants.C_YELLOWAMMOSSLOT2_2, T5_Constants.C_YELLOWAMMOSSLOT3_2);

        private bool HasGreenBoughtAmmo() => HasAmmoBought(m_GreenAmmos,
            T5_Constants.C_GREENAMMOSSLOT1, T5_Constants.C_GREENAMMOSSLOT2, T5_Constants.C_GREENAMMOSSLOT3,
            T5_Constants.C_GREENAMMOSSLOT1_2, T5_Constants.C_GREENAMMOSSLOT2_2, T5_Constants.C_GREENAMMOSSLOT3_2);

        private void UpdateAmmos()
        {
            m_WhiteAmmos = ReadInts(
                T5_Constants.C_WHITEAMMOSSLOT1, T5_Constants.C_WHITEAMMOSSLOT2, T5_Constants.C_WHITEAMMOSSLOT3,
                T5_Constants.C_WHITEAMMOSSLOT1_2, T5_Constants.C_WHITEAMMOSSLOT2_2, T5_Constants.C_WHITEAMMOSSLOT3_2);

            m_BlueAmmos = ReadInts(
                T5_Constants.C_BLUEAMMOSSLOT1, T5_Constants.C_BLUEAMMOSSLOT2, T5_Constants.C_BLUEAMMOSSLOT3,
                T5_Constants.C_BLUEAMMOSSLOT1_2, T5_Constants.C_BLUEAMMOSSLOT2_2, T5_Constants.C_BLUEAMMOSSLOT3_2);

            m_YellowAmmos = ReadInts(
                T5_Constants.C_YELLOWAMMOSSLOT1, T5_Constants.C_YELLOWAMMOSSLOT2, T5_Constants.C_YELLOWAMMOSSLOT3,
                T5_Constants.C_YELLOWAMMOSSLOT1_2, T5_Constants.C_YELLOWAMMOSSLOT2_2, T5_Constants.C_YELLOWAMMOSSLOT3_2);

            m_GreenAmmos = ReadInts(
                T5_Constants.C_GREENAMMOSSLOT1, T5_Constants.C_GREENAMMOSSLOT2, T5_Constants.C_GREENAMMOSSLOT3,
                T5_Constants.C_GREENAMMOSSLOT1_2, T5_Constants.C_GREENAMMOSSLOT2_2, T5_Constants.C_GREENAMMOSSLOT3_2);
        }

        private void UpdateChangedWeapon()
        {
            int changedWeaponId = GetChangedWeaponId();
            if (changedWeaponId == -1) return;

            var dict = GetWeaponsDictionary();
            if (dict != null && dict.ContainsKey(changedWeaponId))
            {
                var papSet = GetPapSetForSelectedMap();
                bool isPap = papSet != null && papSet.Contains(changedWeaponId);

                if (!isPap)
                {
                    string gottenWeapon = dict[changedWeaponId];
                    if (!m_WeaponsToNotCount.Any(x => x == gottenWeapon))
                    {
                        m_WeaponsGotten[gottenWeapon].Add(GetBoxHits());
                    }

                    if (m_WeaponsBeingTraded.Any(x => x == gottenWeapon))
                    {
                        SetLastTradeHits(GetCurrentTradeHits());
                        SetCurrentTradeHits(0);
                    }
                }
            }

            UpdateInventories();
        }

        private int GetChangedWeaponId()
        {
            var whiteSlots = new[]
            {
                T5_Constants.C_WHITEWEAPONSLOT1, T5_Constants.C_WHITEWEAPONSLOT2, T5_Constants.C_WHITEWEAPONSLOT3,
                T5_Constants.C_WHITEWEAPONSLOT4, T5_Constants.C_WHITEWEAPONSLOT5, T5_Constants.C_WHITEWEAPONSLOT6,
                T5_Constants.C_WHITEWEAPONSLOT7, T5_Constants.C_WHITEWEAPONSLOT8, T5_Constants.C_WHITEWEAPONSLOT9
            };

            var blueSlots = new[]
            {
                T5_Constants.C_BLUEWEAPONSLOT1, T5_Constants.C_BLUEWEAPONSLOT2, T5_Constants.C_BLUEWEAPONSLOT3,
                T5_Constants.C_BLUEWEAPONSLOT4, T5_Constants.C_BLUEWEAPONSLOT5, T5_Constants.C_BLUEWEAPONSLOT6,
                T5_Constants.C_BLUEWEAPONSLOT7, T5_Constants.C_BLUEWEAPONSLOT8, T5_Constants.C_BLUEWEAPONSLOT9
            };

            var yellowSlots = new[]
            {
                T5_Constants.C_YELLOWWEAPONSLOT1, T5_Constants.C_YELLOWWEAPONSLOT2, T5_Constants.C_YELLOWWEAPONSLOT3,
                T5_Constants.C_YELLOWWEAPONSLOT4, T5_Constants.C_YELLOWWEAPONSLOT5, T5_Constants.C_YELLOWWEAPONSLOT6,
                T5_Constants.C_YELLOWWEAPONSLOT7, T5_Constants.C_YELLOWWEAPONSLOT8, T5_Constants.C_YELLOWWEAPONSLOT9
            };

            var greenSlots = new[]
            {
                T5_Constants.C_GREENWEAPONSLOT1, T5_Constants.C_GREENWEAPONSLOT2, T5_Constants.C_GREENWEAPONSLOT3,
                T5_Constants.C_GREENWEAPONSLOT4, T5_Constants.C_GREENWEAPONSLOT5, T5_Constants.C_GREENWEAPONSLOT6,
                T5_Constants.C_GREENWEAPONSLOT7, T5_Constants.C_GREENWEAPONSLOT8, T5_Constants.C_GREENWEAPONSLOT9
            };

            for (int i = 0; i < whiteSlots.Length; i++)
            {
                int read = BlackOpsLibrary.ReadInt(whiteSlots[i]);
                if (m_WhiteInventory[i] != read) return read;
            }

            for (int i = 0; i < blueSlots.Length; i++)
            {
                int read = BlackOpsLibrary.ReadInt(blueSlots[i]);
                if (m_BlueInventory[i] != read) return read;
            }

            for (int i = 0; i < yellowSlots.Length; i++)
            {
                int read = BlackOpsLibrary.ReadInt(yellowSlots[i]);
                if (m_YellowInventory[i] != read) return read;
            }

            for (int i = 0; i < greenSlots.Length; i++)
            {
                int read = BlackOpsLibrary.ReadInt(greenSlots[i]);
                if (m_GreenInventory[i] != read) return read;
            }

            return -1;
        }

        private void UpdateInventories()
        {
            var white = ReadInts(
                T5_Constants.C_WHITEWEAPONSLOT1, T5_Constants.C_WHITEWEAPONSLOT2, T5_Constants.C_WHITEWEAPONSLOT3,
                T5_Constants.C_WHITEWEAPONSLOT4, T5_Constants.C_WHITEWEAPONSLOT5, T5_Constants.C_WHITEWEAPONSLOT6,
                T5_Constants.C_WHITEWEAPONSLOT7, T5_Constants.C_WHITEWEAPONSLOT8, T5_Constants.C_WHITEWEAPONSLOT9);
            m_WhiteInventory = white;

            var blue = ReadInts(
                T5_Constants.C_BLUEWEAPONSLOT1, T5_Constants.C_BLUEWEAPONSLOT2, T5_Constants.C_BLUEWEAPONSLOT3,
                T5_Constants.C_BLUEWEAPONSLOT4, T5_Constants.C_BLUEWEAPONSLOT5, T5_Constants.C_BLUEWEAPONSLOT6,
                T5_Constants.C_BLUEWEAPONSLOT7, T5_Constants.C_BLUEWEAPONSLOT8, T5_Constants.C_BLUEWEAPONSLOT9);
            m_BlueInventory = blue;

            var yellow = ReadInts(
                T5_Constants.C_YELLOWWEAPONSLOT1, T5_Constants.C_YELLOWWEAPONSLOT2, T5_Constants.C_YELLOWWEAPONSLOT3,
                T5_Constants.C_YELLOWWEAPONSLOT4, T5_Constants.C_YELLOWWEAPONSLOT5, T5_Constants.C_YELLOWWEAPONSLOT6,
                T5_Constants.C_YELLOWWEAPONSLOT7, T5_Constants.C_YELLOWWEAPONSLOT8, T5_Constants.C_YELLOWWEAPONSLOT9);
            m_YellowInventory = yellow;

            var green = ReadInts(
                T5_Constants.C_GREENWEAPONSLOT1, T5_Constants.C_GREENWEAPONSLOT2, T5_Constants.C_GREENWEAPONSLOT3,
                T5_Constants.C_GREENWEAPONSLOT4, T5_Constants.C_GREENWEAPONSLOT5, T5_Constants.C_GREENWEAPONSLOT6,
                T5_Constants.C_GREENWEAPONSLOT7, T5_Constants.C_GREENWEAPONSLOT8, T5_Constants.C_GREENWEAPONSLOT9);
            m_GreenInventory = green;
        }

        private int GetBoxHits()
        {
            return Application.Current.Dispatcher.Invoke(() => BoxHitsCount);
        }

        private void SetBoxHits(int value)
        {
            Application.Current.Dispatcher.Invoke(() => (BoxHitsCount = value));
        }

        private int GetCurrentBoxHits() => Application.Current.Dispatcher.Invoke(() => CurrentBoxHitsCount);
        private int GetCurrentTradeHits() => Application.Current.Dispatcher.Invoke(() => CurrentTradeHitsCount);

        private void SetCurrentBoxHits(int value) => Application.Current.Dispatcher.Invoke(() => (CurrentBoxHitsCount = value));
        private void SetLastBoxHits(int value) => Application.Current.Dispatcher.Invoke(() => (LastBoxHitsCount = value));

        private void SetCurrentTradeHits(int value) => Application.Current.Dispatcher.Invoke(() => (CurrentTradeHitsCount = value));
        private void SetLastTradeHits(int value) => Application.Current.Dispatcher.Invoke(() => (LastTradeHitsCount = value));

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left) DragMove();
        }

        private void RightClick_Ascension(object sender, RoutedEventArgs e) => SetSelectedMap("Ascension");
        private void RightClick_CallOfTheDead(object sender, RoutedEventArgs e) => SetSelectedMap("Call of the Dead");
        private void RightClick_DerRiese(object sender, RoutedEventArgs e) => SetSelectedMap("Der Riese");
        private void RightClick_Five(object sender, RoutedEventArgs e) => SetSelectedMap("Five");
        private void RightClick_KinoDerToten(object sender, RoutedEventArgs e) => SetSelectedMap("Kino der Toten");
        private void RightClick_Moon(object sender, RoutedEventArgs e) => SetSelectedMap("Moon");
        private void RightClick_NachtDerUntoten(object sender, RoutedEventArgs e) => SetSelectedMap("Nacht Der Untoten");
        private void RightClick_ShangriLa(object sender, RoutedEventArgs e) => SetSelectedMap("Shangri-la");
        private void RightClick_ShiNoNuma(object sender, RoutedEventArgs e) => SetSelectedMap("Shi No Numa");
        private void RightClick_Verruckt(object sender, RoutedEventArgs e) => SetSelectedMap("Verruckt");
        private void RightClick_Export(object sender, RoutedEventArgs e) => ExportGame();
        private void RightClick_Exit(object sender, RoutedEventArgs e) => BoxAverageTrackerWindow.Close();

        private void SetSelectedMap(string map)
        {
            Dispatcher.Invoke(() =>
            {
                if (SelectedMap != map) SelectedMap = map;
            });
        }

        private void ExportGame()
        {
            string currentDir = Directory.GetCurrentDirectory();
            string filename = SelectedMap + "_" + (DateTime.Now.ToString().Replace("/", "_").Replace(":", "-")) + ".txt";
            string createdFilepath = Path.Combine(currentDir, filename);

            var toWrite = new StringWriter();

            toWrite.WriteLine("Total hits : " + BoxHitsCount);
            toWrite.WriteLine("Current hits : " + CurrentBoxHitsCount);
            toWrite.WriteLine("Current trade hits : " + CurrentTradeHitsCount);

            foreach (var weapon in m_WeaponsGotten)
            {
                if (weapon.Value.Count > 0)
                {
                    toWrite.WriteLine($"{weapon.Key}= {weapon.Value.Count} (Average = {(float)m_WeaponsBoxHits[weapon.Key] / (float)weapon.Value.Count})");
                }
            }

            File.WriteAllText(createdFilepath, toWrite.ToString());
            Process.Start(createdFilepath);
        }

        private void LoadGame(object sender, RoutedEventArgs e) => LoadGame();

        private void LoadGame()
        {
            var openFileDialog = new System.Windows.Forms.OpenFileDialog();
            if (openFileDialog.ShowDialog() != System.Windows.Forms.DialogResult.OK) return;

            string[] fileText = File.ReadAllLines(openFileDialog.FileName);
            string map = fileText.FirstOrDefault(x => x.StartsWith("Map="))?.Substring("Map=".Length) ?? "";
            string setup = fileText.FirstOrDefault(x => x.StartsWith("Setup="))?.Substring("Setup=".Length) ?? "False";
            string totalHits = fileText.FirstOrDefault(x => x.StartsWith("Total hits="))?.Substring("Total hits=".Length) ?? "0";
            string currentHits = fileText.FirstOrDefault(x => x.StartsWith("Current hits="))?.Substring("Current hits=".Length) ?? "0";
            string tradeHits = fileText.FirstOrDefault(x => x.StartsWith("Current trade hits="))?.Substring("Current trade hits=".Length) ?? "0";

            var weaponsHits = new Dictionary<string, int>(m_WeaponsBoxHits);
            var weaponsGotten = new Dictionary<string, List<int>>(m_WeaponsGotten);

            foreach (string line in fileText)
            {
                if (line.StartsWith("WG-"))
                {
                    int equalLoc = line.IndexOf("=", StringComparison.Ordinal);
                    string weaponName = line.Substring("WG-".Length, equalLoc - "WG-".Length);
                    List<int> gotten = line.Substring(line.LastIndexOf('=') + 1).Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
                    weaponsGotten[weaponName] = gotten;
                }
                else if (line.StartsWith("WH-"))
                {
                    int equalLoc = line.IndexOf("=", StringComparison.Ordinal);
                    string weaponName = line.Substring("WH-".Length, equalLoc - "WH-".Length);
                    int hits = int.Parse(line.Substring(line.LastIndexOf('=') + 1));
                    weaponsHits[weaponName] = hits;
                }
            }

            SelectedMap = map;
            SetBoxHits(int.Parse(totalHits));
            m_WeaponsBoxHits = weaponsHits;
            m_WeaponsGotten = weaponsGotten;
            SetupFinished = bool.Parse(setup);

            RefreshWeaponAverages();
        }

        private void SaveGame(object sender, RoutedEventArgs e) => SaveGame();

        private void SaveGame()
        {
            string currentDir = Directory.GetCurrentDirectory();
            string fileName = "Saved_" + SelectedMap + "_" + (DateTime.Now.ToString().Replace("/", "_").Replace(":", "-")) + ".txt";
            string createdFilePath = Path.Combine(currentDir, fileName);

            var toWrite = new StringWriter();
            toWrite.WriteLine("Map=" + SelectedMap);
            toWrite.WriteLine();
            toWrite.WriteLine("Setup=" + SetupFinished);
            toWrite.WriteLine();
            toWrite.WriteLine("Total hits=" + BoxHitsCount);
            toWrite.WriteLine();
            toWrite.WriteLine("Current hits=" + CurrentBoxHitsCount);
            toWrite.WriteLine();
            toWrite.WriteLine("Current trade hits=" + CurrentTradeHitsCount);
            toWrite.WriteLine();

            foreach (var weapon in m_WeaponsGotten)
            {
                if (weapon.Value.Count > 0)
                {
                    toWrite.WriteLine("WG-" + weapon.Key + "=" + string.Join(",", weapon.Value));
                }
            }
            toWrite.WriteLine();

            foreach (var weapon in m_WeaponsBoxHits)
            {
                toWrite.WriteLine("WH-" + weapon.Key + "=" + weapon.Value);
            }

            File.WriteAllText(createdFilePath, toWrite.ToString());
            Process.Start(createdFilePath);
        }

        private void SetTextFont(object sender, RoutedEventArgs e)
        {
            var color = (TextForeground as System.Windows.Media.SolidColorBrush).Color;
            System.Drawing.FontStyle fontStyle = System.Drawing.FontStyle.Regular;

            if (TextFontStyle == FontStyles.Italic) fontStyle = System.Drawing.FontStyle.Italic;
            if (TextFontWeight == FontWeights.Bold) fontStyle |= System.Drawing.FontStyle.Bold;

            var fontDialog = new System.Windows.Forms.FontDialog()
            {
                AllowVerticalFonts = false,
                MinSize = 0,
                MaxSize = 0,
                Font = new System.Drawing.Font(TextFontFamily.Source, TextSize, fontStyle),
                Color = System.Drawing.Color.FromArgb(color.A, color.R, color.G, color.B),
                ShowColor = true,
            };

            if (fontDialog.ShowDialog() != System.Windows.Forms.DialogResult.Cancel)
            {
                TextFontFamily = new System.Windows.Media.FontFamily(fontDialog.Font.FontFamily.Name);
                TextForeground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(fontDialog.Color.R, fontDialog.Color.G, fontDialog.Color.B));
                TextSize = fontDialog.Font.Size;
                TextFontStyle = fontDialog.Font.Style.HasFlag(System.Drawing.FontStyle.Italic) ? FontStyles.Italic : FontStyles.Normal;
                TextFontWeight = fontDialog.Font.Style.HasFlag(System.Drawing.FontStyle.Bold) ? FontWeights.Bold : FontWeights.Regular;
            }
        }

        private void ToggleSetupFinished(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem menuItem) SetupFinished = menuItem.IsChecked;
        }

        private void AutoDisplayClick(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem menuItem) AutoDisplay = menuItem.IsChecked;
        }

        private void ToggleShowCurrentBoxHits(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem menuItem) ShowCurrentBoxHits = menuItem.IsChecked;
        }

        private void ToggleShowCurrentTradeHits(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem menuItem) ShowCurrentTradeHits = menuItem.IsChecked;
        }

        private void AboutClick(object sender, RoutedEventArgs e)
        {
            System.Windows.Forms.MessageBox.Show("Version 2.0", "About", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
        }

        private void SetAverageTextFont(object sender, RoutedEventArgs e)
        {
            var color = (AverageTextForeground as System.Windows.Media.SolidColorBrush).Color;
            System.Drawing.FontStyle fontStyle = System.Drawing.FontStyle.Regular;

            if (AverageTextFontStyle == FontStyles.Italic) fontStyle = System.Drawing.FontStyle.Italic;
            if (AverageTextFontWeight == FontWeights.Bold) fontStyle = System.Drawing.FontStyle.Bold;

            var fontDialog = new System.Windows.Forms.FontDialog()
            {
                AllowVerticalFonts = false,
                MinSize = 0,
                MaxSize = 0,
                Font = new System.Drawing.Font(AverageTextFontFamily.Source, AverageTextSize, fontStyle),
                Color = System.Drawing.Color.FromArgb(color.A, color.R, color.G, color.B),
                ShowColor = true,
            };

            if (fontDialog.ShowDialog() != System.Windows.Forms.DialogResult.Cancel)
            {
                AverageTextFontFamily = new System.Windows.Media.FontFamily(fontDialog.Font.FontFamily.Name);
                AverageTextForeground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(fontDialog.Color.R, fontDialog.Color.G, fontDialog.Color.B));
                AverageTextSize = fontDialog.Font.Size;
                AverageTextFontStyle = fontDialog.Font.Style.HasFlag(System.Drawing.FontStyle.Italic) ? FontStyles.Italic : FontStyles.Normal;
                AverageTextFontWeight = fontDialog.Font.Style.HasFlag(System.Drawing.FontStyle.Bold) ? FontWeights.Bold : FontWeights.Regular;
            }
        }

        string GetConfigValue(string[] configText, string key, string defaultValue)
        {
            var line = configText.FirstOrDefault(x => x.StartsWith(key + "="));
            return line == null ? defaultValue : line.Substring(key.Length + 1);
        }

        private void LoadApplicationConfig()
        {
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "ApplicationConfig.txt");
            if (!File.Exists(filePath)) return;

            string[] fileText = File.ReadAllLines(filePath);

            string boxHitsFont = GetConfigValue(fileText, "BoxHitsFont", "");
            string boxHitsColor = GetConfigValue(fileText, "BoxHitsColor", "#FFFFFFFF");
            string boxHitsSize = GetConfigValue(fileText, "BoxHitsSize", "30");
            string boxHitsStyle = GetConfigValue(fileText, "BoxHitsStyle", "Normal");
            string boxHitsWeight = GetConfigValue(fileText, "BoxHitsWeight", "Normal");
            string averagesFont = GetConfigValue(fileText, "AveragesFont", "");
            string averagesColor = GetConfigValue(fileText, "AveragesColor", "#FFFFFFFF");
            string averagesSize = GetConfigValue(fileText, "AveragesSize", "12.5");
            string averagesStyle = GetConfigValue(fileText, "AveragesStyle", "Normal");
            string averagesWeight = GetConfigValue(fileText, "AveragesWeight", "Normal");
            string totalHeight = GetConfigValue(fileText, "TotalHeight", "100");
            string totalWidth = GetConfigValue(fileText, "TotalWidth", "275");
            string autoDisplay = GetConfigValue(fileText, "AutoDisplay", "True");
            string showCurrentBoxHits = GetConfigValue(fileText, "ShowCurrentBoxHits", "False");
            string showCurrentTradeHits = GetConfigValue(fileText, "ShowCurrentTradeHits", "True");

            TextFontFamily = new System.Windows.Media.FontFamily(boxHitsFont);
            TextForeground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(boxHitsColor));
            TextSize = float.Parse(boxHitsSize);
            TextFontStyle = (FontStyle)(new FontStyleConverter()).ConvertFromString(boxHitsStyle);
            TextFontWeight = (FontWeight)(new FontWeightConverter()).ConvertFromString(boxHitsWeight);

            AverageTextFontFamily = new System.Windows.Media.FontFamily(averagesFont);
            AverageTextForeground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(averagesColor));
            AverageTextSize = float.Parse(averagesSize);
            AverageTextFontStyle = (FontStyle)(new FontStyleConverter()).ConvertFromString(averagesStyle);
            AverageTextFontWeight = (FontWeight)(new FontWeightConverter()).ConvertFromString(averagesWeight);

            TotalHeight = int.Parse(totalHeight);
            TotalWidth = int.Parse(totalWidth);
            AutoDisplay = bool.Parse(autoDisplay);
            ShowCurrentBoxHits = bool.Parse(showCurrentBoxHits);
            ShowCurrentTradeHits = bool.Parse(showCurrentTradeHits);
        }

        private void SaveApplicationConfig()
        {
            string createdFilepath = Path.Combine(Directory.GetCurrentDirectory(), "ApplicationConfig.txt");
            var toWrite = new StringWriter();

            toWrite.WriteLine("BoxHitsFont=" + TextFontFamily.Source);
            toWrite.WriteLine("BoxHitsColor=" + (TextForeground as System.Windows.Media.SolidColorBrush).Color.ToString());
            toWrite.WriteLine("BoxHitsSize=" + TextSize);
            toWrite.WriteLine("BoxHitsStyle=" + TextFontStyle);
            toWrite.WriteLine("BoxHitsWeight=" + TextFontWeight);

            toWrite.WriteLine("AveragesFont=" + AverageTextFontFamily.Source);
            toWrite.WriteLine("AveragesColor=" + (AverageTextForeground as System.Windows.Media.SolidColorBrush).Color.ToString());
            toWrite.WriteLine("AveragesSize=" + AverageTextSize);
            toWrite.WriteLine("AveragesStyle=" + AverageTextFontStyle);
            toWrite.WriteLine("AveragesWeight=" + AverageTextFontWeight);

            toWrite.WriteLine("TotalHeight=" + TotalHeight);
            toWrite.WriteLine("TotalWidth=" + TotalWidth);
            toWrite.WriteLine("AutoDisplay=" + AutoDisplay);
            toWrite.WriteLine("ShowCurrentBoxHits=" + ShowCurrentBoxHits);
            toWrite.WriteLine("ShowCurrentTradeHits=" + ShowCurrentTradeHits);

            File.WriteAllText(createdFilepath, toWrite.ToString());
        }

        private void ShowCounting(object sender, RoutedEventArgs e)
        {
            if (countWeaponsWindow != null) return;

            var mapWeapons = GetWeaponsDictionary() ?? new Dictionary<int, string>();
            List<string> weapons = mapWeapons.Values.ToList();
            if (SelectedMap != "Nacht Der Untoten" && SelectedMap != "Moon" && SelectedMap != "MainMenu")
            {
                weapons.Add("Teddy bear");
            }

            countWeaponsWindow = new CountWeapons(weapons, m_WeaponsToNotCount, m_WeaponsToDisplay);
            countWeaponsWindow.ShowDialog();
            m_WeaponsToNotCount = countWeaponsWindow.WeaponsToNotCount.ToList();
            m_WeaponsToDisplay = countWeaponsWindow.WeaponsToDisplay.ToList();
            RefreshWeaponAverages();
            countWeaponsWindow = null;
        }

        private void ShowTrading(object sender, RoutedEventArgs e)
        {
            if (countWeaponsWindow != null) return;

            var mapWeapons = GetWeaponsDictionary() ?? new Dictionary<int, string>();
            List<string> weapons = mapWeapons.Values.ToList();

            tradeWeaponsWindow = new TradeWeapons(weapons, m_WeaponsBeingTraded);
            tradeWeaponsWindow.ShowDialog();
            m_WeaponsBeingTraded = tradeWeaponsWindow.WeaponsBeingTraded.ToList();
            tradeWeaponsWindow = null;
        }

        private Dictionary<int, string> GetWeaponsDictionary()
        {
            switch (SelectedMap)
            {
                case "Ascension": return BlackOpsLibrary.AscensionWeapons;
                case "Call of the Dead": return BlackOpsLibrary.CallOfTheDeadWeapons;
                case "Der Riese": return BlackOpsLibrary.DerRieseWeapons;
                case "Five": return BlackOpsLibrary.FiveWeapons;
                case "Kino der Toten": return BlackOpsLibrary.KinoDerTotenWeapons;
                case "Moon": return BlackOpsLibrary.MoonWeapons;
                case "Nacht Der Untoten": return BlackOpsLibrary.NachtDerUntotenWeapons;
                case "Shangri-la": return BlackOpsLibrary.ShangriLaWeapons;
                case "Shi No Numa": return BlackOpsLibrary.ShiNoNumaWeapons;
                case "Verruckt": return BlackOpsLibrary.VerrucktWeapons;
                default: return null;
            }
        }

        private bool PlayersHaveAllTradingWeapons()
        {
            if (m_WeaponsBeingTraded == null || m_WeaponsBeingTraded.Count == 0) return true;

            var dict = GetWeaponsDictionary();
            if (dict == null) return false;

            foreach (var weaponName in m_WeaponsBeingTraded)
            {
                var idsForWeapon = dict.Where(kv => string.Equals(kv.Value, weaponName, StringComparison.OrdinalIgnoreCase)).Select(kv => kv.Key).ToList();
                if (!idsForWeapon.Any())
                {
                    return false;
                }

                bool present = idsForWeapon.Any(id =>
                    m_WhiteInventory.Contains(id) ||
                    m_BlueInventory.Contains(id) ||
                    m_YellowInventory.Contains(id) ||
                    m_GreenInventory.Contains(id));

                if (!present) return false;
            }

            return true;
        }

        private HashSet<int> GetPapSetForSelectedMap()
        {
            switch (SelectedMap)
            {
                case "Ascension":
                    return new HashSet<int> { 8, 10, 17, 19, 30, 34, 40, 43, 45, 48, 50, 52, 54, 56, 58, 60, 62, 64, 68, 70, 72, 74, 76 };
                case "Call of the Dead":
                    return new HashSet<int> { 9, 11, 18, 20, 31, 36, 43, 46, 48, 51, 53, 55, 57, 59, 61, 63, 65, 67, 69, 71, 73, 75, 78, 80 };
                case "Der Riese":
                    return new HashSet<int> { 31, 32, 33, 34, 35, 37, 38, 40, 41, 43, 44, 45, 46, 47, 48, 49, 50, 51, 52, 53, 54, 77, 79 };
                case "Five":
                    return new HashSet<int> { 9, 11, 18, 20, 31, 35, 41, 44, 46, 49, 51, 53, 55, 57, 59, 61, 63, 65, 68, 70, 73, 75, 77 };
                case "Kino der Toten":
                    return new HashSet<int> { 10, 12, 19, 21, 34, 38, 44, 47, 49, 52, 54, 56, 58, 60, 62, 64, 66, 68, 71, 73, 75, 77, 79 };
                case "Moon":
                    return new HashSet<int> { 10, 12, 19, 21, 34, 38, 44, 47, 49, 52, 54, 56, 58, 60, 62, 64, 66, 68, 70, 72, 75, 81 };
                case "Shangri-la":
                    return new HashSet<int> { 9, 11, 18, 20, 31, 35, 41, 44, 46, 49, 51, 53, 55, 57, 59, 61, 63, 65, 68, 70, 72, 74, 76 };
                default:
                    return null;
            }
        }

        private void RefreshWeaponAverages()
        {
            var weaponAverages = new ObservableCollection<KeyValuePair<string, float>>();

            foreach (var wtd in m_WeaponsToDisplay)
            {
                float divider = m_WeaponsGotten.ContainsKey(wtd) && m_WeaponsGotten[wtd].Count > 0 ? m_WeaponsGotten[wtd].Count : 1;
                float avg = m_WeaponsBoxHits.ContainsKey(wtd) ? ((float)m_WeaponsBoxHits[wtd]) / divider : 0f;
                weaponAverages.Add(new KeyValuePair<string, float>(wtd, avg));
            }

            WeaponAverages = weaponAverages;
        }
    }
}