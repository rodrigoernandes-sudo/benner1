using System;
using System.IO;
using System.Runtime.Serialization.Json;
using WpfApp.Models;

namespace WpfApp.Services
{
    public class JsonDataService
    {
        private readonly string _filePath;
        private readonly object _syncRoot = new object();

        public JsonDataService(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("O caminho do arquivo de dados deve ser informado.", "filePath");
            }

            _filePath = filePath;
        }

        public DataStore Load()
        {
            lock (_syncRoot)
            {
                EnsureDirectory();

                if (!File.Exists(_filePath) || new FileInfo(_filePath).Length == 0)
                {
                    DataStore emptyStore = new DataStore();
                    Save(emptyStore);
                    return emptyStore;
                }

                try
                {
                    using (FileStream stream = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        DataContractJsonSerializer serializer = CreateSerializer();
                        DataStore store = serializer.ReadObject(stream) as DataStore;
                        return Normalize(store);
                    }
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(
                        "Não foi possível ler o arquivo de dados JSON. Verifique o conteúdo de Data\\dados.json.",
                        ex);
                }
            }
        }

        public void Save(DataStore store)
        {
            if (store == null)
            {
                throw new ArgumentNullException("store");
            }

            lock (_syncRoot)
            {
                EnsureDirectory();
                string tempFile = _filePath + ".tmp";

                try
                {
                    using (FileStream stream = new FileStream(tempFile, FileMode.Create, FileAccess.Write, FileShare.None))
                    {
                        DataContractJsonSerializer serializer = CreateSerializer();
                        serializer.WriteObject(stream, Normalize(store));
                        stream.Flush();
                    }

                    if (File.Exists(_filePath))
                    {
                        string backupFile = _filePath + ".bak";
                        File.Copy(_filePath, backupFile, true);

                        try
                        {
                            File.Copy(tempFile, _filePath, true);
                            File.Delete(tempFile);
                            File.Delete(backupFile);
                        }
                        catch
                        {
                            if (File.Exists(backupFile))
                            {
                                File.Copy(backupFile, _filePath, true);
                                File.Delete(backupFile);
                            }

                            throw;
                        }
                    }
                    else
                    {
                        File.Move(tempFile, _filePath);
                    }
                }
                catch
                {
                    if (File.Exists(tempFile))
                    {
                        File.Delete(tempFile);
                    }

                    throw;
                }
            }
        }

        private static DataContractJsonSerializer CreateSerializer()
        {
            return new DataContractJsonSerializer(typeof(DataStore));
        }

        private static DataStore Normalize(DataStore store)
        {
            if (store == null)
            {
                store = new DataStore();
            }

            if (store.Pessoas == null)
            {
                store.Pessoas = new System.Collections.Generic.List<Pessoa>();
            }

            if (store.Produtos == null)
            {
                store.Produtos = new System.Collections.Generic.List<Produto>();
            }

            if (store.Pedidos == null)
            {
                store.Pedidos = new System.Collections.Generic.List<Pedido>();
            }

            foreach (Pedido pedido in store.Pedidos)
            {
                if (pedido.Itens == null)
                {
                    pedido.Itens = new System.Collections.Generic.List<ItemPedido>();
                }
            }

            return store;
        }

        private void EnsureDirectory()
        {
            string directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }
    }
}
