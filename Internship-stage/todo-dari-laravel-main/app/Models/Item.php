<?php

namespace App\Models;

use Illuminate\Console\View\Components\Task;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\BelongsToMany;
use Illuminate\Database\Eloquent\Relations\HasMany;

class Item extends Model
{

    use HasFactory;
    protected $fillable = [
        'name',
    ];

    public function list(): BelongsTo
    {
        return $this->belongsTo(TodoList::class);
    }
    public function user(): BelongsTo
    {
        return $this->belongsTo(User::class);
    }
}
