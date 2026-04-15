using Battleship;
using System.Diagnostics;
using System.Media;

namespace BattleShips
{
    public partial class Form1 : Form
    {
        private Button[,] _humanPlayerButtons;
        private Button[,] _computerPlayerButtons;

        internal PlayingField HumanPlayerField { get; init; }
        internal PlayingField ComputerPlayerField { get; init; }
        public Button[,] HumanPlayerButtons { get => _humanPlayerButtons; set => _humanPlayerButtons = value; }
        public Button[,] ComputerPlayerButtons { get => _computerPlayerButtons; set => _computerPlayerButtons = value; }

        internal Player HumanPlayer { get; set; }
        internal Player ComputerPlayer { get; set; }
        public Random RND { get; set; } = new Random();
        private ComputerAI _computerAI;
        private Label _gameStatusLabel;
        public Form1()
        {
            InitializeComponent();

            // chci deklarovat 2 hrace, 1 pocitac, 1 clovek
            HumanPlayer = new Player(new ShipPlacingState());
            ComputerPlayer = new Player(new IdleState());

            // vizualizace herniho pole
            var size = 32;
            var offset = 6;

            // inicializace herniho pole (PlayingField)
            var width = 10;
            var height = 10;

            HumanPlayerButtons = new Button[width, height];
            ComputerPlayerButtons = new Button[width, height];

            HumanPlayerField = SetupField(size, offset, width, height, BoardOwner.Human, out _humanPlayerButtons);
            ComputerPlayerField = SetupField(size, offset, width, height, BoardOwner.Computer, out _computerPlayerButtons);

            _computerAI = new ComputerAI(HumanPlayerField);

            // Vytvo¯enÌ labelu pro zobrazenÌ stavu hry
            _gameStatusLabel = new Label
            {
                Text = "Umisùov·nÌ lodÌ...",
                Location = new Point(10, (size + offset) * height + 20),
                AutoSize = true,
                Font = new Font("Arial", 12, FontStyle.Bold)
            };
            Controls.Add(_gameStatusLabel);
        }

        private PlayingField SetupField(int size, int offset, int width, int height,
            BoardOwner owner, out Button[,] buttons)
        {
            var playerField = new PlayingField(width, height, owner);

            // vytvoreni tlacitek reprezentujici herni pole
            var tileButtons = new Button[height, width];
            var flowPanel = new FlowLayoutPanel();
            flowPanel.Size = new Size((size + offset) * width,
                (size + offset) * height);

            if (owner == BoardOwner.Computer)
            {
                flowPanel.Location = new Point((width + 1) * (size + offset), 0);
            }

            Controls.Add(flowPanel);

            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    var button = new Button();
                    button.Size = new Size(size, size);
                    flowPanel.Controls.Add(button);
                    tileButtons[j, i] = button;
                    // kazdy ovladaci prvek ma vlastnost Tag
                    // Tag je vlastnost typu object?, tzn. muze obsahovat cokoliv
                    // proto proste priradim vlastnika hraci desky
                    // do Tag vlastnosti tlacitka
                    // navic se mi hodi indexy tlacitka
                    button.Tag = (owner, (j, i));
                    button.BackColor = Color.Navy;
                    //button.Location = new Point(i * (size + offset), j * (size + offset));
                    //Controls.Add(button);

                    // zprovozneni tlacitek kdyz uz je zvizualizuju
                    button.Click += ButtonClick;
                    button.MouseDown += ButtonMouseDown;
                    button.MouseEnter += ButtonMouseEnter;
                    button.MouseLeave += ButtonMouseLeave;
                }
            }

            buttons = tileButtons;

            return playerField;
        }

        private void ButtonMouseDown(object? sender, MouseEventArgs e)
        {
            if (HumanPlayer.PlayerState is ShipPlacingState placingState)
            {
                placingState._isHorizontal = e.Button == MouseButtons.Left;

                if (e.Button == MouseButtons.Right)
                    ButtonClick(sender, e); // Click se s·m nespustÌ, vol·me ruËnÏ
            }
        }

        private void ButtonMouseLeave(object? sender, EventArgs e)
        {
            if (sender is Button btn)
            {

            }
            //btn.BackColor = Color.Navy;


            //// FAZE UMISTOVANI
            // odvizualizovat "ghost" lode
        }

        private void ButtonMouseEnter(object? sender, EventArgs e)
        {
            // pokud lidsky hrac umistuje lode, ukazuju nahled lodi

            // podle typu poles a stavu hrace konam akce

            if (sender is Button btn)
            {
                var (owner, (j, i)) = ((BoardOwner owner, (int j, int i)))btn.Tag;
            }

            //btn.BackColor = Color.DeepPink;

            //// FAZE UMISTOVANI
            // vizualizace umisteni lodi
        }
        

        private async void ButtonClick(object? sender, EventArgs e)
        {
            // podle typu pole a stavu hrace konam akce
            if (sender is Button btn)
            {
                var (owner, (j, i)) = ((BoardOwner owner, (int j, int i)))btn.Tag;

                // Kdyû je hr·Ë idle, poËÌtaË je na tahu
                // Hr·Ë m˘ûe klikat jen na poËÌtaËovu desku, ne na svou
                if (HumanPlayer.PlayerState is IdleState && owner == BoardOwner.Human)
                {
                    return; // Ignoruj klik na vlastnÌ desku bÏhem tahu poËÌtaËe
                }

                switch (HumanPlayer.PlayerState)
                {
                    case IdleState:
                        // hrac neni na tahu, hraje pocitac

                        // po tahu pocitace, pokud neni idle, chci aby hral dal
                        switch (ComputerPlayer.PlayerState)
                        {
                            case IdleState:
                                // nekonecna smycka, shodim program
                                throw new Exception("Nemozny stav: hrac idle, pocitac idle");

                            case ShipPlacingState:
                                {
                                    //ComputerPlayer.Play(ComputerPlayerField, ComputerPlayerButtons, j, i);
                                    var finished = ComputerPlayer.Play(ComputerPlayerField, ComputerPlayerButtons, j, i);
                                    // mam jeste lode k umisteni: umistuju dal, zavolam tah pocitace
                                    if (finished)
                                    {
                                        // nemam lode k umisteni:
                                        // pocitac jde idle
                                        ComputerPlayer.ChangeState(new IdleState());

                                        // zacne tipovat hrac
                                        HumanPlayer.ChangeState(new BattleState());

                                    }
                                    else
                                    {
                                        // dalsi tah pocitace => kliknu na nahodne policko u pocitacoveho hrace
                                        j = RND.Next(ComputerPlayerField.Width);
                                        i = RND.Next(ComputerPlayerField.Height);

                                        if (ComputerPlayer.PlayerState is ShipPlacingState computerPlacingState)
                                            computerPlacingState._isHorizontal = RND.Next(2) == 0;
                                        // zavolam kliknuti
                                        await Task.Delay(500);
                                        ComputerPlayerButtons[j, i].PerformClick();
                                    }

                                    break;
                                }

                            case BattleState:
                                {
                                    //ComputerPlayer.Play(HumanPlayerField, HumanPlayerButtons, j, i);
                                    var finished = ComputerPlayer.Play(HumanPlayerField, HumanPlayerButtons, j, i);

                                    // Zaznamen·me v˝sledek do AI
                                    bool isHit = HumanPlayerField.Tiles[j, i] == TileType.Hit;
                                    _computerAI.RegisterMove(j, i, isHit);

                                    // ZjistÌme, zda byla loÔ potopena
                                    if (isHit && HumanPlayerField.IsShipSunk(j, i))
                                    {
                                        _computerAI.ResetOnShipSunk();
                                    }

                                    // Aktualizujeme stav hry
                                    UpdateGameStatus();

                                    // podle toho jestli se trefim, bud pokracuju v hadani nebo ne

                                    // netrefim se: menim stav na idle, hrac na tipovani
                                    if (finished)
                                    {
                                        ComputerPlayer.ChangeState(new IdleState());
                                        HumanPlayer.ChangeState(new BattleState());
                                    }
                                    else
                                    {
                                        // trefim se: volam dalsi tah pocitace
                                        (j, i) = _computerAI.GetNextMove();
                                        // zavolam kliknuti
                                        await Task.Delay(500);
                                        ComputerPlayerButtons[j, i].PerformClick();
                                        // Aktualizujeme stav hry po tahu poËÌtaËe
                                        await Task.Delay(100);
                                        UpdateGameStatus();
                                    }

                                    break;
                                }
                        }
                        break;


                    case ShipPlacingState:
                        if (owner == BoardOwner.Human)
                        {
                            //HumanPlayer.Play(HumanPlayerField, HumanPlayerButtons, j, i);
                            var finished = HumanPlayer.Play(HumanPlayerField, HumanPlayerButtons, j, i);

                            // bud se cyklim => nemenim stav a umistuju lode dal
                            // nemenim stav HU
                            if (finished)
                            {
                                // umistil jsem vse HU => I, PC => S
                                HumanPlayer.ChangeState(new IdleState());
                                ComputerPlayer.ChangeState(new ShipPlacingState());
                                // zavolam kliknuti pocitacoveho hrace
                                // dalsi tah pocitace => kliknu na nahodne policko u pocitacoveho hrace
                                j = RND.Next(ComputerPlayerField.Width);
                                i = RND.Next(ComputerPlayerField.Height);
                                //// zavolam kliknuti
                                await Task.Delay(500);
                                ComputerPlayerButtons[j, i].PerformClick();
                            }
                        }
                        break;

                    case BattleState:
                        if (owner == BoardOwner.Computer)
                        {
                            var finished = HumanPlayer.Play(ComputerPlayerField, ComputerPlayerButtons, j, i);

                            // Zaznamen·me v˝sledek do AI
                            bool isHit = ComputerPlayerField.Tiles[j, i] == TileType.Hit;
                            _computerAI.RegisterMove(j, i, isHit);

                            // ZjistÌme, zda byla loÔ potopena
                            if (isHit && ComputerPlayerField.IsShipSunk(j, i))
                            {
                                _computerAI.ResetOnShipSunk();
                            }

                            // Aktualizujeme stav hry
                            UpdateGameStatus();

                            // netrefim se => jdu idle, tipuje pocitac
                            if (finished)
                            {
                                HumanPlayer.ChangeState(new IdleState());
                                ComputerPlayer.ChangeState(new BattleState());
                                // necham pocitac kliknout na nejake tlacitko
                                (j, i) = _computerAI.GetNextMove();
                                //// zavolam kliknuti
                                await Task.Delay(500);
                                ComputerPlayerButtons[j, i].PerformClick();
                                // Aktualizujeme stav hry po tahu poËÌtaËe
                                await Task.Delay(100);
                                UpdateGameStatus();
                            }

                            // trefim se => tipuju dal, tzn. nemenim stav, nedelam nic
                        }
                        break;
                }


                //if (owner == BoardOwner.Human)
                //{
                //Debug.WriteLine($"tlacitko {btn} obsahuje data {btn.Tag}");
                //// 1) pole hrace, hrac umistuje => umistuju lode
                //// 2) pole hrace, hrac dela cokoliv jineho => nic

                //// do budoucna
                //// Player.Play(BoardOwner.owner ...);
                //}
                //else
                //{
                //Debug.WriteLine($"tlacitko {btn} obsahuje data {btn.Tag}");
                //// 3) pole soupere, hrac tipuje => logika pro zasahy
                //// 4) pole soupere, hrac dela cokoliv jineho => nic
                //}

                ////// FAZE UMISTOVANI
                //// na kliknuti na prazdne policko umistit lod
                //var ship = ShipType.Battleship;
                //var point = new Point(j, i);
                //PlacePlayerShip(ship, point, false);
            }
            //var btn = sender as Button;

        }

        /// <summary>
        /// Aktualizuje stav hry a kontroluje konec
        /// </summary>
        private void UpdateGameStatus()
        {
            if (HumanPlayer.PlayerState is BattleState)
            {
                int humanSunken = ComputerPlayerField.SunkenShipsCount;
                int computerSunken = HumanPlayerField.SunkenShipsCount;

                _gameStatusLabel.Text = $"PoËÌtaË potopil: {computerSunken}/5 | Ty jsi potopil: {humanSunken}/5";

                // Kontrola, zda poËÌtaË vyhr·l
                if (HumanPlayerField.AllShipsSunk)
                {
                    EndGame("PoËÌtaË vyhr·l!");
                }
                // Kontrola, zda hr·Ë vyhr·l
                else if (ComputerPlayerField.AllShipsSunk)
                {
                    EndGame("Ty jsi vyhr·l!");
                }
            }
        }

        /// <summary>
        /// UkonËuje hru a zobrazuje vÌtÏze
        /// </summary>
        private void EndGame(string winner)
        {
            MessageBox.Show(winner, "Konec hry", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _gameStatusLabel.Text = $"KONEC HRY - {winner}";
            _gameStatusLabel.ForeColor = Color.Red;
            _gameStatusLabel.Font = new Font("Arial", 14, FontStyle.Bold);
        }

    }
}