using Data_Proj.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Proj.Core.Interfaces
{
    public interface ISongService
    {
        Task<List<Song>> GetAllSongAsync(
            string? search = null,
            int? release = null,
            string? sortOrder = null);
        Task<Song?> GetSongByIdAsync(int id);
        Task<Song?> GeSongDetailAsync(int id);
        Task AddSongAsync(Song song);
        Task UpdateSongAsync(Song song, List<int> playlistsIds);
        Task DeleteSongAsync(int id);
    }
}
