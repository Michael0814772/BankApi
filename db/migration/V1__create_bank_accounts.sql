CREATE TABLE bank_accounts (
    id SERIAL PRIMARY KEY,
    owner VARCHAR(100) NOT NULL,
    balance NUMERIC(15,2) NOT NULL,
    created_at TIMESTAMP NOT NULL DEFAULT NOW()
);
CREATE INDEX idx_bank_accounts_owner ON bank_accounts(owner);
CREATE INDEX idx_bank_accounts_created_at ON bank_accounts(created_at);
CREATE INDEX idx_bank_accounts_balance ON bank_accounts(balance);