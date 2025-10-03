using System;
using Roflue;
using GameConsole.MenusSystem;

namespace GameConsole.MenusSystem
{
    public sealed class MenuSkills : Menus
    {
        private static Fighter? s_PendingTarget;
        internal static void SetTarget(Fighter fighter) => s_PendingTarget = fighter;

        private Fighter? _target;

        public MenuSkills(MenuManager manager) : base(manager) { }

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

            WriteCenteredFull("SKILLS", 1, ConsoleColor.White);

            if (_target != null)
            {
                string nameText = $"NAME : {_target.Name}";
                string typeText = $"TYPE : {_target.ElemType}";

                string text = nameText + "     |     " + typeText;
                WriteAt(10, 2, text, ConsoleColor.White, ConsoleColor.Black);
            }
            int rowY = 4;

            if (_target == null)
            {
                WriteAt(2, rowY, "(0 Entity Select)", ConsoleColor.Gray);
            }
            else
            {
                var list = _target.ListLearnedSkill;
                if (list == null || list.Count == 0)
                {
                    WriteAt(2, rowY, "(0 Skill learn)", ConsoleColor.Gray);
                }
                else
                {
                    foreach (var skill in list)
                    {
                        if (rowY >= windowHeight - 2) break;

                        string skillName = PrettySkillName(skill.Name.ToString());
                        string lineText1 = $"NAME : {skillName}";
                        string lineText2 = $"Description : {skill.Description}";
                        string lineText3 = $"POWER : {skill.Power} | COST : {skill.ManaCost} | ACCURACY : {skill.Accuracy}";

                        WriteAt(2, rowY, new string(' ', Math.Max(1, windowWidth - 1)));
                        rowY++;
                        WriteAt(2, rowY, lineText1, ConsoleColor.Gray);
                        rowY++;
                        WriteAt(2, rowY, lineText2, ConsoleColor.Gray);
                        rowY++;
                        WriteAt(2, rowY, lineText3, ConsoleColor.Gray);

                        rowY += 2;
                    }
                }
            }

            // ===== Footer =====
            int footerRowY = windowHeight - 2;
            WriteAt(1, footerRowY, new string(' ', Math.Max(1, windowWidth - 1)));
            string rightFooterText = "[Échap] Retour";
            int rightFooterX = Math.Max(1, windowWidth - rightFooterText.Length - 1);
            WriteAt(rightFooterX, footerRowY, rightFooterText, ConsoleColor.White);
        }

        public override void HandleInput(ConsoleKey key)
        {
            switch (key)
            {
                case ConsoleKey.Escape:
                    Manager.SwitchMenu(MenuManager.IndexMenu.STATS);
                    break;
            }
        }


        private static string PrettySkillName(string raw)
        {
            return raw.Replace('_', ' ');
        }
    }
}
