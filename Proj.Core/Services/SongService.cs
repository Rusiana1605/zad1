using Data_Proj;
using Data_Proj.Entities;
using Microsoft.EntityFrameworkCore;
using Proj.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Proj.Core.Services
{
    public class SongService : ISongService
    {
        private readonly MusicDbContext context;

        public SongService(MusicDbContext context)
        {
            this.context = context;
        }

        public async Task AddSongAsync(Song song)
        {
            context.Songs.Add(song);
            await context.SaveChangesAsync();
        }

        public async Task DeleteSongAsync(int id)
        {
            var song = await context.Songs
                .Include(x => x.SongPlaylists)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (song != null)
            {
                context.SongPlaylists.RemoveRange(song.SongPlaylists);
                context.Songs.Remove(song);
                await context.SaveChangesAsync();
            }
        }

        public async Task<Song?> GeSongDetailAsync(int id)
        {
            return await context.Songs
                .Include(x => x.SongPlaylists)
                    .ThenInclude(x => x.Playlist)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Song>> GetAllSongAsync(
            string? search = null,
            int? release = null,
            string? sortOrder = null)
        {
            IQueryable<Song> query = context.Songs
                .Include(s => s.Artist)
                .Include(x => x.SongPlaylists)
                    .ThenInclude(x => x.Playlist);

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x => x.Title.Contains(search));
            }

            if (release.HasValue)
            {
                string releaseText = release.Value.ToString();
                query = query.Where(t => t.ReleaseYear != null && t.ReleaseYear.ToString()!.Contains(releaseText));
            }

            switch (sortOrder)
            {
                case "title_asc":
                    query = query.OrderBy(h => h.Title).ThenBy(d => d.ReleaseYear);
                    break;
                case "title_desc":
                    query = query.OrderByDescending(h => h.Title).ThenBy(d => d.ReleaseYear);
                    break;
                case "release_year":
                    query = query.OrderBy(h => h.ReleaseYear).ThenBy(h => h.Title);
                    break;
                default:
                    query = query.OrderBy(h => h.Title).ThenBy(d => d.ReleaseYear);
                    break;
            }

            return await query.ToListAsync();
        }

        public async Task<Song?> GetSongByIdAsync(int id)
        {
            return await context.Songs
                .Include(x => x.Artist)
                .Include(x => x.SongPlaylists)
                    .ThenInclude(x => x.Playlist)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpdateSongAsync(Song song, List<int>? playlistsIds)
        {
            song.SongPlaylists.Clear();

            if (playlistsIds != null)
            {
                foreach (var playlistId in playlistsIds.Distinct())
                {
                    song.SongPlaylists.Add(new SongPlaylist
                    {
                        SongId = song.Id,
                        PlaylistId = playlistId
                    });
                }
            }

            await context.SaveChangesAsync();
        }
    }
}
