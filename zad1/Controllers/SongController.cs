using Data_Proj;
using Data_Proj.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proj.Core.Interfaces;
using System.Numerics;
using zad1.ViewModels.Artist;
using zad1.ViewModels.Song;

namespace zad1.Controllers
{
    public class SongController : Controller
    {
        private readonly ISongService songserv;
        private readonly IPlaylistService playlistserv;
        private readonly IArtistSevice artistserv;

        public SongController(
            ISongService songserv,
            IArtistSevice artistserv,
            IPlaylistService playlistserv)
        {
            this.songserv = songserv;
            this.artistserv = artistserv;
            this.playlistserv = playlistserv;
        }

        public async Task<IActionResult> Index()
        {
            var songs = await songserv.GetAllSongAsync();
            var model = songs.Select(song => new SongIndexViewModel
            {
                Id = song.Id,
                Title = song.Title,
                ReleaseYear = song.ReleaseYear,
                ArtistName = song.Artist?.Name ?? string.Empty,
                PlaylistName = string.Join(", ", song.SongPlaylists
                    .Where(sp => sp.Playlist != null)
                    .Select(sp => sp.Playlist.Title))
            }).ToList();

            return View(model);
        }

        public async Task<IActionResult> GetFilteredSongs(
            string? search = null,
            int? release = null,
            string? sortOrder = null)
        {
            var songs = await songserv.GetAllSongAsync(search, release, sortOrder);
            var result = songs.Select(d => new
            {
                Id = d.Id,
                Title = d.Title,
                ReleaseYear = d.ReleaseYear,
                ArtistName = d.Artist?.Name ?? string.Empty
            }).ToList();

            return Json(result);
        }

        public async Task<IActionResult> Create()
        {
            var viewModel = new SongCreateViewModel
            {
                Artists = await GetArtistsSelectListAsync()
            };
            await LoadSongs();
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SongCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var song = new Song
                {
                    Title = model.Title,
                    ReleaseYear = model.ReleaseYear,
                    ArtistId = model.ArtistId
                };

                if (model.PlaylistsIds != null)
                {
                    foreach (var playlistId in model.PlaylistsIds.Distinct())
                    {
                        song.SongPlaylists.Add(new SongPlaylist
                        {
                            PlaylistId = playlistId
                        });
                    }
                }

                await songserv.AddSongAsync(song);
                return RedirectToAction(nameof(Index));
            }

            model.Artists = await GetArtistsSelectListAsync();
            await LoadSongs(model.PlaylistsIds);
            return View(model);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var song = await songserv.GeSongDetailAsync(id.Value);
            if (song == null) return NotFound();

            var songViewModel = new SongDetailsViewModel
            {
                Id = song.Id,
                Title = song.Title,
                ReleaseYear = song.ReleaseYear,
                ArtistName = song.Artist?.Name ?? string.Empty,
                ArtistGenre = song.Artist?.Genre ?? string.Empty,
                ArtistFoundedYear = song.Artist?.FoundedYear ?? 0,
                Playlists = song.SongPlaylists
                    .Where(dp => dp.Playlist != null)
                    .Select(dp => $"{dp.Playlist.Id} {dp.Playlist.Title}")
                    .ToList()
            };

            return View(songViewModel);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var song = await songserv.GetSongByIdAsync(id.Value);
            if (song == null) return NotFound();

            var selectedPlaylists = song.SongPlaylists.Select(sp => sp.PlaylistId).ToList();

            var viewModel = new SongEditViewModel
            {
                Id = song.Id,
                Title = song.Title,
                ReleaseYear = song.ReleaseYear,
                ArtistId = song.ArtistId,
                PlaylistIds = selectedPlaylists,
                Artists = await GetArtistsSelectListAsync()
            };

            await LoadSongs(selectedPlaylists);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SongEditViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var song = await songserv.GetSongByIdAsync(id);
                if (song == null) return NotFound();

                song.Title = model.Title;
                song.ReleaseYear = model.ReleaseYear;
                song.ArtistId = model.ArtistId;

                await songserv.UpdateSongAsync(song, model.PlaylistIds);
                return RedirectToAction(nameof(Index));
            }

            model.Artists = await GetArtistsSelectListAsync();
            await LoadSongs(model.PlaylistIds);
            return View(model);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var song = await songserv.GetSongByIdAsync(id.Value);
            if (song == null) return NotFound();

            var songViewModel = new SongDeleteViewModel
            {
                Id = song.Id,
                Title = song.Title
            };

            return View(songViewModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var song = await songserv.GetSongByIdAsync(id);
            if (song != null)
            {
                await songserv.DeleteSongAsync(id);
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<IEnumerable<SelectListItem>> GetArtistsSelectListAsync()
        {
            var artists = await artistserv.GetAllArtistsAsync();
            return artists.Select(a => new SelectListItem
            {
                Value = a.Id.ToString(),
                Text = a.Name
            }).ToList();
        }

        public async Task LoadSongs(List<int>? selectedPlaylists = null)
        {
            var playlists = await playlistserv.GetAllPlaylistsAsync();
            var items = playlists.Select(p => new
            {
                p.Id,
                Name = $"{p.Title} {p.Description}"
            }).ToList();

            ViewBag.Playlists = new MultiSelectList(items, "Id", "Name", selectedPlaylists);
        }
    }
}
