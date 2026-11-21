using System;
using Recreo.Core;

namespace Recreo.Common
{
    /// What a menu screen's camera can do (D69, v1.8): fly through the main menu's town to another screen's spot.
    /// MenuCameraMoves is the real one; tests use a fake.
    public interface IMenuMoves
    {
        /// Whether a move to that screen is possible now: both screens show the town, camera moves are on in
        /// DioramaConfig, Reduce animations is off, and no move is already running.
        bool CanMoveTo(string sceneName);

        /// Fades this screen's buttons and text out, then calls arrived: the next screen may open. That screen flies
        /// the camera from this screen's spot to its own ("load first, fly after", so Unity's slow scene-switch frame
        /// falls on a still picture).
        void MoveTo(string sceneName, Action arrived);
    }

    /// How the menu screens open each other (D69): with a camera move when one is possible, otherwise with the
    /// usual fade to black. During a move the next screen loads in the background while this screen's buttons fade
    /// out, and opens without the fade to black once they have; it then flies the camera to its own spot.
    public static class MenuNavigation
    {
        public static void Go(string sceneName, ISceneLoader scenes, IMenuMoves moves)
        {
            if (moves == null || !moves.CanMoveTo(sceneName))
            {
                scenes.Load(sceneName);
                return;
            }
            var arrived = false;
            moves.MoveTo(sceneName, () => arrived = true);
            scenes.LoadWithoutFade(sceneName, () => arrived);
        }
    }
}
