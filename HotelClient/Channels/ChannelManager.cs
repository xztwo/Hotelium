using Grpc.Core;
using Grpc.Net.Client;
using System;
using System.Collections.Generic;
using System.Net.Http;

namespace HotelClient
{
    public static class ChannelManager
    {
        private static readonly Dictionary<string, GrpcChannel> _channels = new Dictionary<string, GrpcChannel>();

        private static readonly Dictionary<string, string> _serviceAddresses = new Dictionary<string, string>
        {
            {"Auth", "https://localhost:5001"},
            {"Booking", "https://localhost:5003"},
            {"Cleaning", "https://localhost:5005"},
            {"Client", "https://localhost:5007"},
            {"RoomControl", "https://localhost:5009"},
            {"Accom", "https://localhost:5011"},
            {"Repair", "https://localhost:5013"},
        };

        public static GrpcChannel GetChannel(string serviceName)
        {
            // Упрощенная проверка - если канал существует, возвращаем его
            if (_channels.TryGetValue(serviceName, out var channel))
            {
                return channel;
            }

            if (!_serviceAddresses.TryGetValue(serviceName, out var address))
            {
                throw new ArgumentException($"Unknown service: {serviceName}");
            }

            var socketsHandler = new SocketsHttpHandler
            {
                PooledConnectionIdleTimeout = Timeout.InfiniteTimeSpan,
                KeepAlivePingDelay = TimeSpan.FromSeconds(60),
                KeepAlivePingTimeout = TimeSpan.FromSeconds(30),
                EnableMultipleHttp2Connections = true,
                // Отключаем проверку сертификата для dev-режима
                SslOptions = { RemoteCertificateValidationCallback = (sender, certificate, chain, errors) => true }
            };

            var newChannel = GrpcChannel.ForAddress(address, new GrpcChannelOptions
            {
                HttpHandler = socketsHandler,
                DisposeHttpClient = true
            });

            _channels[serviceName] = newChannel;
            return newChannel;
        }

        public static void ShutdownAll()
        {
            foreach (var channel in _channels.Values)
            {
                try
                {
                    channel.Dispose();
                }
                catch { /* Ignore errors */ }
            }
            _channels.Clear();
        }
    }
}