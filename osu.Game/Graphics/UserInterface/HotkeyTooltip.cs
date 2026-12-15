// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Allocation;
using osu.Framework.Extensions.Color4Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Cursor;
using osu.Framework.Graphics.Effects;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Localisation;
using osu.Game.Graphics.Sprites;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Graphics.UserInterface
{
    public partial class HotkeyTooltip : VisibilityContainer, ITooltip<HotkeyTooltipData>
    {
        private OsuSpriteText text = null!;
        private HotkeyDisplay hotkeyDisplay = null!;

        [BackgroundDependencyLoader]
        private void load(OsuColour colours)
        {
            AutoSizeAxes = Axes.Both;
            CornerRadius = 5;
            Masking = true;
            EdgeEffect = new EdgeEffectParameters
            {
                Type = EdgeEffectType.Shadow,
                Colour = Color4.Black.Opacity(0.15f),
                Radius = 5,
            };

            Children = new Drawable[]
            {
                new Box
                {
                    RelativeSizeAxes = Axes.Both,
                    Alpha = 0.9f,
                    Colour = colours.Gray3,
                },
                new FillFlowContainer
                {
                    AutoSizeAxes = Axes.Both,
                    Margin = new MarginPadding(5),
                    Spacing = new Vector2(5),
                    Children = new Drawable[]
                    {
                        text = new OsuSpriteText
                        {
                            Anchor = Anchor.CentreLeft,
                            Origin = Anchor.CentreLeft,
                            Font = OsuFont.Style.Caption1,
                        },
                        hotkeyDisplay = new HotkeyDisplay
                        {
                            Anchor = Anchor.CentreLeft,
                            Origin = Anchor.CentreLeft,
                            Alpha = 0,
                        },
                    }
                }
            };
        }

        protected override void PopIn() => this.FadeIn(200);

        protected override void PopOut() => this.FadeOut(200);

        public void Move(Vector2 pos) => Position = pos;

        public void SetContent(HotkeyTooltipData content)
        {
            text.Text = content.Description;

            if (content.Hotkey != null)
            {
                hotkeyDisplay.Hotkey = content.Hotkey.Value;
                hotkeyDisplay.Alpha = 1;
            }
            else
            {
                hotkeyDisplay.Alpha = 0;
            }
        }
    }

    public class HotkeyTooltipData
    {
        public LocalisableString Description;
        public Hotkey? Hotkey;
    }
}
