-- Initialize PGMQ extension and queues
-- This script runs automatically when PostgreSQL container starts

-- Install PGMQ extension
CREATE EXTENSION IF NOT EXISTS pgmq;

-- Create main queues
SELECT pgmq.create('ngcp_commands');
SELECT pgmq.create('ngcp_events');
SELECT pgmq.create('ngcp_dlq');

-- Create per-BC queues (optional, for priority/isolation)
SELECT pgmq.create('ngcp_account_servicing_commands');
SELECT pgmq.create('ngcp_customer_commands');
SELECT pgmq.create('ngcp_payments_commands');

-- Grant permissions to ngcp user
GRANT ALL ON ALL TABLES IN SCHEMA pgmq TO ngcp;
GRANT ALL ON ALL SEQUENCES IN SCHEMA pgmq TO ngcp;
GRANT USAGE ON SCHEMA pgmq TO ngcp;

-- Create indexes for better performance
-- (PGMQ creates its own indexes, but we can add custom ones if needed)

-- Log successful initialization
DO $$
BEGIN
    RAISE NOTICE 'PGMQ initialized successfully with queues: ngcp_commands, ngcp_events, ngcp_dlq';
END $$;
