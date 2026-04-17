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
        #region Properties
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
        #endregion

        #region Members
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
        #endregion

        // TODO: move to each specific game
        private static readonly HashSet<string> s_SpecialWeapons = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Thundergun", "Matrioshka", "Crossbow", "Ballistic Knife", "Scavenger", "VR-11",
            "Wunderwaffe DG-2", "Winter's howl", "Wavegun", "31-79 Jgb 215"
        };

        // TODO: move to each specific game
        private static readonly string[] s_AllWeaponNames = new[]
        {
            "Python", "CZ75", "G11", "FAMAS", "Spectre", "CZ75x2", "SPAS-12", "HS-10", "AUG", "Galil", "Commando",
            "FN FAL", "Dragunov", "L96A1", "RPK", "HK21", "M72 LAW", "China Lake", "Gersh", "Matrioshka", "Ray Gun",
            "Thundergun", "Crossbow", "Ballistic Knife", "Scavenger", "VR-11", "Wunderwaffe DG-2", "Winter's howl",
            "QED", "Wavegun", "31-79 Jgb 215", "Teddy Bear"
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
                    "You're closing the box hits tracker but it has registered box hits.\n" +
                    "Do you want to save the stats and the game before closing it ?",
                    "Save & Exit",
                    System.Windows.Forms.MessageBoxButtons.YesNo,
                    System.Windows.Forms.MessageBoxIcon.Question
                );

                if (dialogResult == System.Windows.Forms.DialogResult.Yes)
                {
                    SaveGame();
                    ExportGame();
                }
            }

            BoxTracker.m_ProcessHandle = null;
            BoxTracker.m_BlackOpsProcess = null;
            GameConnectedString = "Game not connected";

            Application.Current?.Shutdown();
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            ListMaps.ContextMenu = ContextMenu = (ContextMenu)Resources["MainMenu"];
            LoadApplicationConfig();

            await Task.Run(() => {
                try
                {
                    UpdateTracking();
                }
                catch (Exception)
                {
                }
            });
        }

        private void UpdateTracking()
        {
            while (true)
            {
                if (BoxTracker.IsGameClosed())
                {
                    BoxTracker.m_ProcessHandle = null;
                    BoxTracker.m_BlackOpsProcess = null;
                    GameConnectedString = "Game not connected";
                    Thread.Sleep(1000);
                    continue;
                }

                bool boxChoosingWeapon = false;
                int timeSinceLastBoxChoose = 0;

                int previousTime = BoxTracker.currentGame.TimeCount;

                int prevWhitePoints = BoxTracker.currentGame.WhitePoints;
                int prevWhiteKills = BoxTracker.currentGame.WhiteKills;
                int prevWhiteDowns = BoxTracker.currentGame.WhiteDowns;
                int prevWhiteRevives = BoxTracker.currentGame.WhiteRevives;

                int prevBluePoints = BoxTracker.currentGame.BluePoints;
                int prevBlueKills = BoxTracker.currentGame.BlueKills;
                int prevBlueDowns = BoxTracker.currentGame.BlueDowns;
                int prevBlueRevives = BoxTracker.currentGame.BlueRevives;

                int prevYellowPoints = BoxTracker.currentGame.YellowPoints;
                int prevYellowKills = BoxTracker.currentGame.YellowKills;
                int prevYellowDowns = BoxTracker.currentGame.YellowDowns;
                int prevYellowRevives = BoxTracker.currentGame.YellowRevives;

                int prevGreenPoints = BoxTracker.currentGame.GreenPoints;
                int prevGreenKills = BoxTracker.currentGame.GreenKills;
                int prevGreenDowns = BoxTracker.currentGame.GreenDowns;
                int prevGreenRevives = BoxTracker.currentGame.GreenRevives;

                InitializeInventories();

                while (BoxTracker.m_BlackOpsProcess != null && !BoxTracker.m_BlackOpsProcess.HasExited)
                {
                    Thread.Sleep(50);
                    GameConnectedString = string.Empty;

                    var mapId = BoxTracker.currentGame.MapId;
                    var mapData = BoxTracker.GetMapDataById(mapId);
                    var timeCount = BoxTracker.currentGame.TimeCount;
                    var mapUpdated = timeCount < 50 || string.IsNullOrEmpty(SelectedMap);
                    var sameFrame = timeCount == previousTime;

                    // map restarted
                    if (mapUpdated)
                    {
                        UpdateSelectedMap(mapId);
                        RefreshWeaponAverages();
                        ResetTracking();
                        continue;
                    }

                    // don't check on the same frame
                    if (sameFrame)
                    {
                        continue;
                    }

                    // shouldnt be running on this map
                    if (mapData == null || !mapData.Allowed)
                    {
                        continue;
                    }

                    int whitePoints = BoxTracker.currentGame.WhitePoints;
                    int whiteKills = BoxTracker.currentGame.WhiteKills;
                    int whiteDowns = BoxTracker.currentGame.WhiteDowns;
                    int whiteRevives = BoxTracker.currentGame.WhiteRevives;

                    int bluePoints = BoxTracker.currentGame.BluePoints;
                    int blueKills = BoxTracker.currentGame.BlueKills;
                    int blueDowns = BoxTracker.currentGame.BlueDowns;
                    int blueRevives = BoxTracker.currentGame.BlueRevives;

                    int yellowPoints = BoxTracker.currentGame.YellowPoints;
                    int yellowKills = BoxTracker.currentGame.YellowKills;
                    int yellowDowns = BoxTracker.currentGame.YellowDowns;
                    int yellowRevives = BoxTracker.currentGame.YellowRevives;

                    int greenPoints = BoxTracker.currentGame.GreenPoints;
                    int greenKills = BoxTracker.currentGame.GreenKills;
                    int greenDowns = BoxTracker.currentGame.GreenDowns;
                    int greenRevives = BoxTracker.currentGame.GreenRevives;

                    bool whiteHasHit = BoxTracker.currentGame.HasHitBox(
                        prevWhitePoints,
                        whitePoints,
                        prevWhiteKills,
                        whiteKills,
                        prevWhiteDowns,
                        whiteDowns
                    );
                    bool blueHasHit = BoxTracker.currentGame.HasHitBox(
                        prevBluePoints,
                        bluePoints,
                        prevBlueKills,
                        blueKills,
                        prevBlueDowns,
                        blueDowns
                    );
                    bool yellowHasHit = BoxTracker.currentGame.HasHitBox(
                        prevYellowPoints,
                        yellowPoints,
                        prevYellowKills,
                        yellowKills,
                        prevYellowDowns,
                        yellowDowns
                    );
                    bool greenHasHit = BoxTracker.currentGame.HasHitBox(
                        prevGreenPoints,
                        greenPoints,
                        prevGreenKills,
                        greenKills,
                        prevGreenDowns,
                        greenDowns
                    );
                    bool boxWasHit = whiteHasHit || blueHasHit || yellowHasHit || greenHasHit;

                    bool inventoryHasChanged = HasWhiteInventoryChanged()
                        || HasBlueInventoryChanged()
                        || HasYellowInventoryChanged()
                        || HasGreenInventoryChanged();
                    bool ammoBought = HasWhiteBoughtAmmo()
                        || HasBlueBoughtAmmo()
                        || HasYellowBoughtAmmo()
                        || HasGreenBoughtAmmo();
                    bool refreshAverages = false;

                    if (ammoBought)
                    {
                        UpdateAmmos();
                    }

                    // box got hit
                    if (boxWasHit)
                    {
                        if (!inventoryHasChanged && !ammoBought)
                        {
                            SetBoxHits(GetBoxHits() + 1);
                            SetCurrentBoxHits(GetCurrentBoxHits() + 1);

                            boxChoosingWeapon = true;
                            timeSinceLastBoxChoose = 0;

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

                        refreshAverages = true;
                    }

                    bool whiteGotTeddy = HasGottenTeddyBear(prevWhitePoints, whitePoints, prevWhiteKills, whiteKills, prevWhiteRevives, whiteRevives);
                    bool blueGotTeddy = HasGottenTeddyBear(prevBluePoints, bluePoints, prevBlueKills, blueKills, prevBlueRevives, blueRevives);
                    bool yellowGotTeddy = HasGottenTeddyBear(prevYellowPoints, yellowPoints, prevYellowKills, yellowKills, prevYellowRevives, yellowRevives);
                    bool greenGotTeddy = HasGottenTeddyBear(prevGreenPoints, greenPoints, prevGreenKills, greenKills, prevGreenRevives, greenRevives);

                    if (whiteGotTeddy || blueGotTeddy || yellowGotTeddy || greenGotTeddy)
                    {
                        if (!m_WeaponsToNotCount.Any(x => x == "Teddy Bear"))
                        {
                            if (SetupFinished)
                            {
                                m_WeaponsGotten["Teddy Bear"].Add(GetBoxHits());
                                refreshAverages = true;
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
                            refreshAverages = true;
                        }
                        UpdateInventories();
                    }

                    if (boxChoosingWeapon && timeSinceLastBoxChoose >= 70)
                    {
                        boxChoosingWeapon = false;

                        if (SetupFinished)
                        {
                            foreach (var diff in m_WhiteTmpInventory.Where(p => !m_WhiteInventory.Contains(p)))
                            {
                                AddBoxHitForSpecificWeapon(diff);
                                refreshAverages = true;
                            }

                            foreach (var diff in m_BlueTmpInventory.Where(p => !m_BlueInventory.Contains(p)))
                            {
                                AddBoxHitForSpecificWeapon(diff);
                                refreshAverages = true;
                            }

                            foreach (var diff in m_YellowTmpInventory.Where(p => !m_YellowInventory.Contains(p)))
                            {
                                AddBoxHitForSpecificWeapon(diff);
                                refreshAverages = true;
                            }

                            foreach (var diff in m_GreenTmpInventory.Where(p => !m_GreenInventory.Contains(p)))
                            {
                                AddBoxHitForSpecificWeapon(diff);
                                refreshAverages = true;
                            }
                        }

                        WeaponAverages = new ObservableCollection<KeyValuePair<string, float>>(WeaponAverages.ToList());
                    }

                    if (refreshAverages)
                    {
                        RefreshWeaponAverages();
                    }

                    previousTime = timeCount;
                    timeSinceLastBoxChoose++;

                    prevWhitePoints = whitePoints;
                    prevWhiteKills = whiteKills;
                    prevWhiteDowns = whiteDowns;
                    prevWhiteRevives = whiteRevives;

                    prevBluePoints = bluePoints;
                    prevBlueKills = blueKills;
                    prevBlueDowns = blueDowns;
                    prevBlueRevives = blueRevives;

                    prevYellowPoints = yellowPoints;
                    prevYellowKills = yellowKills;
                    prevYellowDowns = yellowDowns;
                    prevYellowRevives = yellowRevives;

                    prevGreenPoints = greenPoints;
                    prevGreenKills = greenKills;
                    prevGreenDowns = greenDowns;
                    prevGreenRevives = greenRevives;

                    UpdateAmmos();
                }
            }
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

        private void UpdateSelectedMap(int mapId)
        {
            MapData mapData = BoxTracker.GetMapDataById(mapId);
            if (mapData == null)
            {
                SetSelectedMap("Main Menu");
                m_WeaponsToDisplay = new List<string>();
                m_WeaponsBeingTraded = new List<string>();
                return;
            }

            string mapName = mapData.MapName;
            if (SelectedMap != mapName)
            {
                Console.WriteLine($"Selected map: {mapName}");

                SetSelectedMap(mapName);
                m_WeaponsToDisplay = new List<string>();
                m_WeaponsBeingTraded = mapData.WeaponsBeingTraded;

                if (AutoDisplay)
                {
                    m_WeaponsToDisplay = mapData.AutoDisplayWeapons;
                }
            }
        }

        private void InitializeInventories()
        {
            m_WhiteInventory = BoxTracker.currentGame.WhiteInventory;
            m_BlueInventory = BoxTracker.currentGame.BlueInventory;
            m_YellowInventory = BoxTracker.currentGame.YellowInventory;
            m_GreenInventory = BoxTracker.currentGame.GreenInventory;

            m_WhiteAmmos = BoxTracker.currentGame.WhiteAmmos;
            m_BlueAmmos = BoxTracker.currentGame.BlueAmmos;
            m_YellowAmmos = BoxTracker.currentGame.YellowAmmos;
            m_GreenAmmos = BoxTracker.currentGame.GreenAmmos;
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
                if (!m_WeaponsToNotCount.Any(x => x == "Teddy Bear"))
                {
                    m_WeaponsBoxHits["Teddy Bear"]++;
                }
            }
        }

        private bool HasWhiteInventoryChanged()
        {
            var inventory = BoxTracker.currentGame.WhiteInventory;
            for (int i = 0; i < inventory.Count(); i++)
            {
                if (m_WhiteInventory[i] != inventory[i])
                {
                    Console.WriteLine(m_WhiteInventory[i] + " -> " + inventory[i]);
                    return true;
                }
            }

            return false;
        }

        private bool HasBlueInventoryChanged()
        {
            var inventory = BoxTracker.currentGame.BlueInventory;
            for (int i = 0; i < inventory.Count(); i++)
            {
                if (m_BlueInventory[i] != inventory[i]) return true;
            }

            return false;
        }

        private bool HasYellowInventoryChanged()
        {
            var inventory = BoxTracker.currentGame.YellowInventory;
            for (int i = 0; i < inventory.Count(); i++)
            {
                if (m_YellowInventory[i] != inventory[i]) return true;
            }

            return false;
        }

        private bool HasGreenInventoryChanged()
        {
            var inventory = BoxTracker.currentGame.GreenInventory;
            for (int i = 0; i < inventory.Count(); i++)
            {
                if (m_GreenInventory[i] != inventory[i]) return true;
            }

            return false;
        }

        private bool HasWhiteBoughtAmmo()
        {
            var ammos = BoxTracker.currentGame.WhiteAmmos;
            for (int i = 0; i < ammos.Count(); i++)
            {
                if (m_WhiteAmmos[i] < ammos[i]) return true;
            }

            return false;
        }

        private bool HasBlueBoughtAmmo()
        {
            var ammos = BoxTracker.currentGame.BlueAmmos;
            for (int i = 0; i < ammos.Count(); i++)
            {
                if (m_BlueAmmos[i] < ammos[i]) return true;
            }

            return false;
        }

        private bool HasYellowBoughtAmmo()
        {
            var ammos = BoxTracker.currentGame.YellowAmmos;
            for (int i = 0; i < ammos.Count(); i++)
            {
                if (m_YellowAmmos[i] < ammos[i]) return true;
            }

            return false;
        }

        private bool HasGreenBoughtAmmo()
        {
            var ammos = BoxTracker.currentGame.GreenAmmos;
            for (int i = 0; i < ammos.Count(); i++)
            {
                if (m_GreenAmmos[i] < ammos[i]) return true;
            }

            return false;
        }

        private void UpdateAmmos()
        {
            m_WhiteAmmos = BoxTracker.currentGame.WhiteAmmos;
            m_BlueAmmos = BoxTracker.currentGame.BlueAmmos;
            m_YellowAmmos = BoxTracker.currentGame.YellowAmmos;
            m_GreenAmmos = BoxTracker.currentGame.GreenAmmos;
        }

        private void UpdateChangedWeapon()
        {
            int changedWeaponId = GetChangedWeaponId();
            if (changedWeaponId == -1) return;

            var dict = GetWeaponsDictionary();
            if (dict != null && dict.ContainsKey(changedWeaponId))
            {
                int mapId = BoxTracker.currentGame.MapId;
                var papSet = BoxTracker.GetMapDataById(mapId).UpgradedWeaponIds;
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
            var whiteSlots = BoxTracker.currentGame.WhiteInventory;
            for (int i = 0; i < whiteSlots.Count(); i++)
            {
                int read = BoxTracker.ReadInt(whiteSlots[i]);
                if (m_WhiteInventory[i] != read) return read;
            }

            var blueSlots = BoxTracker.currentGame.BlueInventory;
            for (int i = 0; i < blueSlots.Count(); i++)
            {
                int read = BoxTracker.ReadInt(blueSlots[i]);
                if (m_BlueInventory[i] != read) return read;
            }

            var yellowSlots = BoxTracker.currentGame.YellowInventory;
            for (int i = 0; i < yellowSlots.Count(); i++)
            {
                int read = BoxTracker.ReadInt(yellowSlots[i]);
                if (m_YellowInventory[i] != read) return read;
            }

            var greenSlots = BoxTracker.currentGame.GreenInventory;
            for (int i = 0; i < greenSlots.Count(); i++)
            {
                int read = BoxTracker.ReadInt(greenSlots[i]);
                if (m_GreenInventory[i] != read) return read;
            }

            return -1;
        }

        private void UpdateInventories()
        {
            m_WhiteInventory = BoxTracker.currentGame.WhiteInventory;
            m_BlueInventory = BoxTracker.currentGame.BlueInventory;
            m_YellowInventory = BoxTracker.currentGame.YellowInventory;
            m_GreenInventory = BoxTracker.currentGame.GreenInventory;

            string print = "Inventory: ";
            int len = m_WhiteInventory.Count;
            for (int i = 0; i < len; i++)
            {
                int value = m_WhiteInventory[i];

                if (i == 0)
                {
                    print += $"{value},";
                }
                else if (i == len - 1)
                {
                    print += $" {value}";
                }
                else
                {
                    print += $" {value},";
                }
            }
            Console.WriteLine(print);
        }

        private Dictionary<int, string> GetWeaponsDictionary()
        {
            var mapData = BoxTracker.GetMapDataByName(SelectedMap);
            bool valid = mapData != null;
            return valid ? mapData.WeaponTable : null;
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
            System.Windows.Forms.MessageBox.Show("Version 2.1", "About", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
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
                weapons.Add("Teddy Bear");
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
    }
}