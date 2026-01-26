using Microsoft.AspNetCore.SignalR;

namespace GameAPI.Services
{
    public class GameHub : Hub
    {
        public async Task JoinGame(string gameId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Game_{gameId}");
        }

        public async Task LeaveGame(string gameId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Game_{gameId}");
        }

        public async Task SendTroopMovement(string gameId, object movementData)
        {
            await Clients.Group($"Game_{gameId}").SendAsync("TroopMovement", movementData);
        }

        public async Task SendCombatResult(string gameId, object combatData)
        {
            await Clients.Group($"Game_{gameId}").SendAsync("CombatResult", combatData);
        }

        public async Task SendGameUpdate(string gameId, object gameState)
        {
            await Clients.Group($"Game_{gameId}").SendAsync("GameUpdate", gameState);
        }
    }
}