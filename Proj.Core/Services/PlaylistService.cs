using Data_Proj;
using Data_Proj.Entities;
using Microsoft.EntityFrameworkCore;
using Proj.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proj.Core.Services
{
    public class PlaylistService : IPlaylistService
    {
        private readonly MusicDbContext context;

        public PlaylistService(MusicDbContext context)
        {
            this.context = context;
        }

        public async Task AddPlaylistAsync(Playlist playlist, List<int> songIds)
        {
            if (songIds != null && songIds.Any())
            {
                foreach (var songId in songIds.Distinct())
                {
                    if (!playlist.SongPlaylists.Any(sp => sp.SongId == songId))
                    {
                        playlist.SongPlaylists.Add(new SongPlaylist
                        {
                            SongId = songId
                        });
                    }
                }
            }

            context.Playlists.Add(playlist);
            await context.SaveChangesAsync();
        }

        public async Task DeletePlaylistAsync(int id)
        {
            var playlist = await context.Playlists.FindAsync(id);
            if (playlist != null)
            {
                context.Playlists.Remove(playlist);
                await context.SaveChangesAsync();
            }
        }

        public async Task<List<Playlist>> GetAllPlaylistsAsync()
        {
            return await context.Playlists
                .Include(x => x.SongPlaylists)
                    .ThenInclude(x => x.Song)
                .ToListAsync();
        }

        public async Task<Playlist?> GetPlaylistByIdAsync(int id)
        {
            return await context.Playlists
                .Include(x => x.SongPlaylists)
                    .ThenInclude(x => x.Song)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Playlist?> GetPlaylistWithSongsAsync(int id)
        {
            return await context.Playlists
                .Include(x => x.SongPlaylists)
                    .ThenInclude(x => x.Song)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpdatePlaylistAsync(Playlist playlist, List<int> songsIds)
        {
            playlist.SongPlaylists.Clear();

            if (songsIds != null && songsIds.Any())
            {
                foreach (var songId in songsIds.Distinct())
                {
                    playlist.SongPlaylists.Add(new SongPlaylist
                    {
                        PlaylistId = playlist.Id,
                        SongId = songId
                    });
                }
            }

            await context.SaveChangesAsync();
        }
    }
}
