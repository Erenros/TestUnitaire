using System;
using Roflue;
using GameConsole.MenusSystem;

namespace GameConsole.MenusSystem
{
    public sealed class MenuStats : Menus
    {
        private static Fighter? s_PendingTarget;
        internal static void SetTarget(Fighter fighter) => s_PendingTarget = fighter;

        private Fighter? _target;

        public MenuStats(MenuManager manager) : base(manager) { }

        public override void Activate()
        {
            base.Activate();

            if (s_PendingTarget != null)
            {
                _target = s_PendingTarget;
                s_PendingTarget = null;
            }

            Draw();
        }

        public override void Draw()
        {
            Console.Clear();

            int windowWidth = Console.WindowWidth;
            int windowHeight = Console.WindowHeight;

            WriteCenteredFull("STATISTIQUE", 1, ConsoleColor.White);

            if (_target != null)
            {
                string nameText = $"NAME : {_target.Name}";
                string typeText = $"TYPE : {_target.ElemType}";

                int separatorColumn = Math.Max(6, 1 + (windowWidth - 2) / 2);
                int leftStartColumn = 2;
                int rightStartColumn = separatorColumn + 6;

                int leftMaxLength = Math.Max(0, separatorColumn - leftStartColumn - 5);
                int rightMaxLength = Math.Max(0, (windowWidth - 1) - rightStartColumn);

                string leftShown = leftMaxLength <= 0 ? string.Empty
                                   : (nameText.Length > leftMaxLength ? nameText.Substring(0, leftMaxLength) : nameText);

                string rightShown = rightMaxLength <= 0 ? string.Empty
                                   : (typeText.Length > rightMaxLength ? typeText.Substring(0, rightMaxLength) : typeText);

                int identityRowY = 2;
                WriteAt(1, identityRowY, new string(' ', Math.Max(1, windowWidth - 1)));
                WriteAt(leftStartColumn, identityRowY, leftShown, ConsoleColor.White, ConsoleColor.Black);
                WriteAt(separatorColumn, identityRowY, "|", ConsoleColor.DarkGray, ConsoleColor.Black);
                WriteAt(rightStartColumn, identityRowY, rightShown, ConsoleColor.White, ConsoleColor.Black);
            }

            int statsRowY = 4;

            if (_target == null)
            {
                WriteAt(2, statsRowY, "(aucune entité sélectionnée)", ConsoleColor.Gray);
            }
            else
            {
                foreach (ActualStat actualKind in Enum.GetValues(typeof(ActualStat)))
                {
                    if (statsRowY >= windowHeight - 2) break;

                    string statName = Pretty(actualKind.ToString());
                    float current = _target.StatsManager.GetActualStat(actualKind);

                    string maxEnumName = actualKind.ToString().Replace("ACTUAL_", "");
                    bool hasMax = Enum.TryParse<MaxStatType>(maxEnumName, out var maxKind);
                    float maxVal = hasMax ? _target.StatsManager.GetMaxStat(maxKind) : 0f;

                    string lineText = $"{statName}:     {FormatNumber(current)}";
                    if (hasMax)
                        lineText += $"   /   {FormatNumber(maxVal)}";

                    WriteAt(1, statsRowY, new string(' ', Math.Max(1, windowWidth - 1)));
                    WriteAt(2, statsRowY, lineText, ConsoleColor.Gray);

                    statsRowY += 1;
                }
            }

            // ===== Footer =====
            int footerRowY = windowHeight - 2;
            WriteAt(1, footerRowY, new string(' ', Math.Max(1, windowWidth - 1)));
            WriteAt(2, footerRowY, "[1] Afficher les Skills", ConsoleColor.White);
            string rightFooterText = "[Échap] Retour";
            int rightFooterX = Math.Max(1, windowWidth - rightFooterText.Length - 1);
            WriteAt(rightFooterX, footerRowY, rightFooterText, ConsoleColor.White);
        }

        public override void HandleInput(ConsoleKey key)
        {
            switch (key)
            {
                case ConsoleKey.D1:
                case ConsoleKey.NumPad1:
                    if (_target != null)
                        MenuSkills.SetTarget(_target);
                    Manager.SwitchMenu(MenuManager.IndexMenu.SKILLS);
                    break;
                case ConsoleKey.Escape:
                    Manager.SwitchMenu(MenuManager.IndexMenu.TEAM);
                    break;
            }
        }

        private static string Pretty(string raw)
        {
            if (raw.StartsWith("ACTUAL_")) raw = raw.Substring("ACTUAL_".Length);
            if (raw.StartsWith("MAX_")) raw = raw.Substring("MAX_".Length);
            return raw.Replace('_', ' ');
        }

        private static string FormatNumber(float value)
        {
            float rounded = MathF.Round(value);
            return MathF.Abs(value - rounded) < 0.0001f ? ((int)rounded).ToString() : value.ToString("0.##");
        }
    }
}
