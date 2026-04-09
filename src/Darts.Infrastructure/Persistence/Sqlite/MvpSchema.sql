-- Schema assumptions for the MVP:
-- 1. The application stores at most one active match at a time.
-- 2. Active and completed matches share the same normalized tables.
-- 3. Match timestamps are infrastructure metadata because the current domain model does not carry them.
-- 4. Saving a match rewrites its child rows for clarity and debuggability.

PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS player_profiles
(
    player_id TEXT NOT NULL PRIMARY KEY,
    display_name TEXT NOT NULL,
    created_utc TEXT NOT NULL,
    is_archived INTEGER NOT NULL
);

CREATE TABLE IF NOT EXISTS matches
(
    match_id TEXT NOT NULL PRIMARY KEY,
    starting_score INTEGER NOT NULL,
    in_rule INTEGER NOT NULL,
    out_rule INTEGER NOT NULL,
    status INTEGER NOT NULL,
    current_player_order INTEGER NOT NULL,
    winner_player_id TEXT NULL,
    started_utc TEXT NOT NULL,
    finished_utc TEXT NULL,
    is_active INTEGER NOT NULL
);

CREATE TABLE IF NOT EXISTS match_players
(
    match_id TEXT NOT NULL,
    player_order INTEGER NOT NULL,
    player_id TEXT NOT NULL,
    display_name TEXT NOT NULL,
    remaining_score INTEGER NOT NULL,
    PRIMARY KEY (match_id, player_order),
    FOREIGN KEY (match_id) REFERENCES matches(match_id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS match_turns
(
    match_id TEXT NOT NULL,
    turn_number INTEGER NOT NULL,
    player_order INTEGER NOT NULL,
    starting_score INTEGER NOT NULL,
    raw_score INTEGER NOT NULL,
    applied_score INTEGER NOT NULL,
    ending_score INTEGER NOT NULL,
    outcome_type INTEGER NOT NULL,
    bust_reason INTEGER NOT NULL,
    PRIMARY KEY (match_id, turn_number),
    FOREIGN KEY (match_id) REFERENCES matches(match_id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS match_turn_throws
(
    match_id TEXT NOT NULL,
    turn_number INTEGER NOT NULL,
    throw_sequence INTEGER NOT NULL,
    board_area INTEGER NOT NULL,
    segment_number INTEGER NULL,
    score INTEGER NOT NULL,
    PRIMARY KEY (match_id, turn_number, throw_sequence),
    FOREIGN KEY (match_id, turn_number) REFERENCES match_turns(match_id, turn_number) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS current_turn_throws
(
    match_id TEXT NOT NULL,
    throw_sequence INTEGER NOT NULL,
    board_area INTEGER NOT NULL,
    segment_number INTEGER NULL,
    score INTEGER NOT NULL,
    PRIMARY KEY (match_id, throw_sequence),
    FOREIGN KEY (match_id) REFERENCES matches(match_id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS app_settings
(
    settings_id INTEGER NOT NULL PRIMARY KEY CHECK (settings_id = 1),
    preferred_starting_score INTEGER NOT NULL,
    use_double_out_by_default INTEGER NOT NULL
);

CREATE INDEX IF NOT EXISTS ix_matches_is_active ON matches(is_active);
CREATE INDEX IF NOT EXISTS ix_matches_status ON matches(status);
CREATE INDEX IF NOT EXISTS ix_match_players_player_id ON match_players(player_id);
