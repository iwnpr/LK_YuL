using System;
using System.Collections.Generic;
using System.Linq;
using Confluent.Kafka;

public class KafkaService
{
    private readonly string _bootstrapServers;

    public KafkaService(string bootstrapServers)
    {
        _bootstrapServers = bootstrapServers;
    }

    ///<inheritdoc/>
    public bool IsAvailable()
    {

        var adminClient = new AdminClientBuilder(new AdminClientConfig
        {
            BootstrapServers = _bootstrapServers
        }).Build();

        try
        {
            // ReSharper disable once UnusedVariable
            var meta = adminClient.GetMetadata(TimeSpan.FromSeconds(20));
        }
        catch (Exception e)
        {
            AppLogger.ForMethod("kafka").Warning(e, "Kafka недоступна: {BootstrapServers}", _bootstrapServers);
            return false;
        }

        return true;
    }

    ///<inheritdoc/>

    public void Produce(IEnumerable<Tuple<string, string>> messages)//Tuple<топик,сообщение>
    {
        if (messages == null)
            return;
        messages = messages.ToArray();

        using (var _producer = new ProducerBuilder<Null, string>(new ProducerConfig
        {
            BootstrapServers = _bootstrapServers,
            // Задержка в мс между отправкой пакетов сообщений, нужно для равномерного распределения сообщений в партициях
            LingerMs = 0,
            // Ожидание сохранения сообщения во всех брокерах кластера, а не только в лидере
            Acks = Acks.All
        }).Build())
        {
            foreach (var message in messages)
            {
                Message<Null, string> kafkaMessage = new Message<Null, string>() { Value = message.Item2 };
                try
                {
                    _producer.Produce(message.Item1, kafkaMessage);
                }
                // В случае переполнения локальной очереди, необходимо выполнить отправку сообщений и сохранить последнее неотправленное сообщение
                catch (ProduceException<Null, string> ex)
                {
                    AppLogger.ForMethod("kafka").Warning(ex, "Локальная очередь Kafka переполнена, выполняем Flush и повтор отправки в топик {Topic}", message.Item1);
                    _producer.Flush(TimeSpan.FromSeconds(10));
                    _producer.Produce(message.Item1, kafkaMessage);
                }
            }

            _producer.Flush(TimeSpan.FromSeconds(10));
        }
    }
}

