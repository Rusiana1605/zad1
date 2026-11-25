using Data_Proj;
using Data_Proj.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proj.Core.Interfaces;
using zad1.ViewModels.Playlist;

namespace zad1.Controllers
{
    public class PlaylistController : Controller
    {
        private readonly IPlaylistService playserv;
        private readonly ISongService songserv;

        public PlaylistController(IPlaylistService playserv, ISongService songserv)
        {
            this.playserv = playserv;
            this.songserv = songserv;
        }

        public async Task<IActionResult> Index()
        {
            var playlists = await playserv.GetAllPlaylistsAsync();
            var model = playlists.Select(p => new PlaylistIndexViewModel
            {
                Id = p.Id,
                Title = p.Title,
                Description = p.Description,
                SongsName = string.Join(", ", p.SongPlaylists
                    .Where(sp => sp.Song != null)
                    .Select(sp => $"{sp.Song.Title} {sp.Song.ReleaseYear}"))
            }).ToList();

            return View(model);
        }

        public async Task<IActionResult> Create()
        {
            await LoadSongs();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PlaylistCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var playlist = new Playlist
                {
                    Title = model.Title,
                    Description = model.Description
                };

                await playserv.AddPlaylistAsync(playlist, model.SongsIds ?? new List<int>());
                return RedirectToAction(nameof(Index));
            }

            await LoadSongs(model.SongsIds ?? new List<int>());
            return View(model);
        }

        public async Task LoadSongs(List<int>? selectedSongs = null)
        {
            var songs = await songserv.GetAllSongAsync();
            var songItems = songs.Select(d => new
            {
                d.Id,
                Name = $"{d.Title} {d.ReleaseYear}"
            }).ToList();

            ViewBag.Songs = new MultiSelectList(songItems, "Id", "Name", selectedSongs);
        }

        public async Task<IActionResult> Details(int id)
        {
            var playlist = await playserv.GetPlaylistWithSongsAsync(id);
            if (playlist == null)
            {
                return NotFound();
            }

            var model = new PlaylistDetailsViewModel
            {
                Id = playlist.Id,
                Title = playlist.Title,
                Description = playlist.Description,
                SongsName = playlist.SongPlaylists
                    .Where(sp => sp.Song != null)
                    .Select(sp => sp.Song.Title)
                    .ToList()
            };

            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var playlist = await playserv.GetPlaylistWithSongsAsync(id);
            if (playlist == null)
            {
                return NotFound();
            }

            var model = new PlaylistEditViewModel
            {
                Id = playlist.Id,
                Title = playlist.Title,
                Description = playlist.Description,
                SongIds = playlist.SongPlaylists.Select(sp => sp.SongId).ToList()
            };

            await LoadSongs(model.SongIds);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PlaylistEditViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var playlist = await playserv.GetPlaylistWithSongsAsync(id);
                if (playlist == null)
                {
                    return NotFound();
                }

                playlist.Title = model.Title;
                playlist.Description = model.Description;

                await playserv.UpdatePlaylistAsync(playlist, model.SongIds ?? new List<int>());
                return RedirectToAction(nameof(Index));
            }

            await LoadSongs(model.SongIds);
            return View(model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var playlist = await playserv.GetPlaylistByIdAsync(id);
            if (playlist == null)
            {
                return NotFound();
            }

            var model = new PlaylistDeleteViewModel
            {
                Id = playlist.Id,
                Title = playlist.Title
            };

            return View(model);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var playlist = await playserv.GetPlaylistByIdAsync(id);
            if (playlist == null)
            {
                return NotFound();
            }

            await playserv.DeletePlaylistAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
