<?php

namespace App\Http\Controllers;

use App\Models\Item;
use App\Models\TodoList;
use Illuminate\Auth\Access\Gate;
use Illuminate\Http\RedirectResponse;
use Illuminate\Http\Request;
use Illuminate\View\View;

class ItemController extends Controller
{
    /**
     * Display a listing of the resource.
     */
    public function index()
    {
        return view('overview.index', [
            'items' => Item::with('Todolist')->get(),
        ]);
    }

    /**
     * Show the form for creating a new resource.
     */
    public function create()
    {
        //
    }

    /**
     * Store a newly created resource in storage.
     */
    public function store(Request $request): RedirectResponse
    {
        $validated = $request->validate([
            'name' => 'required|string|max:255',
            'assigned_user_id' => 'integer',
            'assigned_list_id' => 'required|integer',
            'description' => 'string|max:255',
        ]);

        $request->user()->chirps()->create($validated);

        return redirect(route('chirps.index'));
    }

    /**
     * Display the specified resource.
     */
    public function show(Item $item)
    {
        //
    }

    /**
     * Show the form for editing the specified resource.
     */
    public function edit(Item $item): View
    {
        Gate::authorize('update', $item);

        return view('overview.edit', [
            'item' => $item,
        ]);
    }

    /**
     * Update the specified resource in storage.
     */
    public function update(Request $request, Item $item)
    {
        Gate::authorize('update', $item);

        $validated = $request->validate([
            'name' => 'required|string|max:255',
            'assigned_user_id' => 'integer',
            'assigned_list_id' => 'required|integer',
            'description' => 'string|max:255',
        ]);

        $item->update($validated);

        return redirect(route('chirps.index'));
    }

    /**
     * Remove the specified resource from storage.
     */
    public function destroy(Item $item): RedirectResponse
    {
        Gate::authorize('delete', $item);

        $item->delete();

        return redirect(route('chirps.index'));
    }
}
